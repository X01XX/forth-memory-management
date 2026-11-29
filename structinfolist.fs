\ Functions for a list of structinfos.

0 value structinfo-list-store   \ Storage for a list containing info on all structs.
                                \ Used for memory use print, memory leak checking,
                                \ freeing heap, struct-aware printing of the Forth stack.

\ Check TOS for strectinfo-list.
: is-structinfo-list? ( tos -- t )
    dup is-list?                \ tos bool
    ifnot
        drop
        false
        exit
    then

    dup list-is-empty?          \ tos bool
    if
        drop
        true
        exit
    then

    list-get-links              \ link
    link-get-data               \ data
    is-structinfo?              \ bool
;

\ Deallocate a structinfo list.
: structinfo-list-deallocate ( structinfo-lst -- )
    \ Check arg.
    assert( tos is-structinfo-list? )

    dup struct-get-use-count                        \ structinfo-lst uc
    #2 < if
        [ ' structinfo-deallocate ] literal over    \ structinfo-lst xt structinfo-lst
        list-apply                                  \ Deallocate structinfo instances in the list.

        list-deallocate                                 \ Deallocate list and links.
    else
        struct-dec-use-count
    then
;

\ Deallocate a structinfo list recursively.
: structinfo-list-deallocate-recursive ( structinfo-lst -- )
    \ Check arg.
    assert( tos is-structinfo-list? )

    dup struct-get-use-count                        \ structinfo-lst uc
    #2 < if
        [ ' structinfo-deallocate ] literal over    \ structinfo-lst xt structinfo-lst
        list-apply-recursive                        \ Deallocate structinfo instances in the list.

        list-deallocate-recursive                   \ Deallocate list and links.
    else
        struct-dec-use-count
    then
;

\ Find a structinfo instance in a list, by instance id, if any.
: structinfo-list-find ( id1 si-lst0 -- si t | f )
    \ Check arg.
    assert( tos is-structinfo-list? )

    [ ' structinfo-inst-id-eq ] literal -rot list-find
;

' structinfo-list-find to structinfo-list-find-xt

\ Return the length of the longest struct name.
: structinfo-list-max-name-length ( si-lst0 -- u )
    \ Check args.
    assert( tos is-structinfo-list? )

    \ Init length counter.
    0 swap                       \ cnt si-lst0

    \ Prep for loop.
    list-get-links               \ cnt si-link

    begin
        ?dup
    while
        dup link-get-data       \ cnt si-link si
        structinfo-get-name     \ cnt si-link c-addr u
        nip                     \ cnt si-link u
        rot                     \ si-link u cnt
        max                     \ si-link cnt
        swap                    \ cnt si-link

        link-get-next
    repeat
;

\ Print memory use of structs.
: structinfo-list-print-memory-use ( si-lst0 -- )
    \ Check args.
    assert( tos is-structinfo-list? )

    cr ." Memory use:"
    \ Get/store longest name length.
    dup structinfo-list-max-name-length \ si-lst0 max
    over                                \ si-lst0 max si-lst0

    \ Prep for loop.
    list-get-links                      \ si-lst0 max si-link

    begin
        ?dup
    while
        dup link-get-data               \ si-lst0 max si-link six

        \ Print struct name, and filler.
        dup                             \ si-lst0 max si-link six six
        structinfo-get-name             \ si-lst0 max si-link six c-addr u
        tuck                            \ si-lst0 max si-link six u c-addr u
        cr #4 spaces type               \ si-lst0 max si-link six u
        [char] : emit space
        #3 pick swap -
        spaces           \ si-lst0 max si-link six

        \ Print memory use.
        structinfo-get-mma              \ si-lst0 max si-link mmax
        .mma-usage                      \ si-lst0 max si-link

        link-get-next
    repeat
                                        \ si-lst0 max
    \ Print Summary line.
    cr
    spaces
    #46 spaces ." Totals: "

    \ Sum struct instances in use.
    0 over list-get-links           \ si-lst0 cnt si-link

    begin
        ?dup
    while
        dup link-get-data           \ si-lst0 cnt si-link six
        structinfo-get-mma          \ si-lst0 cnt si-link mmax
        mma-in-use                  \ si-lst0 cnt si-link totx
        rot                         \ si-lst0 si-link totx cnt
        + swap                      \ si-lst0 cnt+ si-link

        link-get-next
    repeat

    \ Print array instances in use.
    #6 dec.r

    \ Sum array memory use.
    0 over list-get-links           \ si-lst0 cnt si-link

    begin
        ?dup
    while
        dup link-get-data           \ si-lst0 cnt si-link six
        structinfo-get-mma          \ si-lst0 cnt si-link mmax
        mma-get-array-memory-use    \ si-lst0 cnt si-link totx
        rot                         \ si-lst0 si-link totx cnt
        + swap                      \ si-lst0 cnt+ si-link

        link-get-next
    repeat

    \ Print array memory use.
    #30 spaces
    #7 dec.r

    \ Sum overhead memory use.
    0 over list-get-links           \ si-lst0 cnt si-link

    begin
        ?dup
    while
        dup link-get-data           \ si-lst0 cnt si-link six
        structinfo-get-mma          \ si-lst0 cnt si-link mmax
        mma-get-overhead-memory-use \ si-lst0 cnt si-link totx
        rot                         \ si-lst0 si-link totx cnt
        + swap                      \ si-lst0 cnt+ si-link

        link-get-next
    repeat

    \ Print overhead memory use.
    #11 spaces #7 dec.r

    \ Sum total memory use.
    0 over list-get-links           \ si-lst0 cnt si-link

    begin
        ?dup
    while
        dup link-get-data           \ si-lst0 cnt si-link six
        structinfo-get-mma          \ si-lst0 cnt si-link mmax
        mma-get-total-memory-use    \ si-lst0 cnt si-link totx
        rot                         \ si-lst0 si-link totx cnt
        + swap                      \ si-lst0 cnt+ si-link

        link-get-next
    repeat

    \ Print total memory use.
    #8 spaces
    dup #9 dec.r
    cell / #8 spaces #7 dec.r

    \ Sum number allocations.
    0 over list-get-links           \ si-lst0 cnt si-link

    begin
        ?dup
    while
        dup link-get-data           \ si-lst0 cnt si-link six
        structinfo-get-mma          \ si-lst0 cnt si-link mmax
        _mma-get-num-allocations    \ si-lst0 cnt si-link allocx
        rot                         \ si-lst0 si-link allocx cnt
        + swap                      \ si-lst0 cnt+ si-link

        link-get-next
    repeat

    \ Print number allocations.
    #7 spaces #12 dec.r

    drop
    cr .stack-structs-xt execute cr	\ si-lst0
;

' structinfo-list-print-memory-use to structinfo-list-print-memory-use-xt

\ Return true if the structinfo-list-store is using a given address
\ for a list, link, or structinfo instance.
: structinfo-list-store-using-addr?  ( addr -- bool )

    \ Check list itself.
    structinfo-list-store           \ addr store
    over =                          \ addr bool
    if
        drop
        true
        exit
    then

    \ Check links and stores.
    structinfo-list-store           \ addr store
    list-get-links                  \ addr lnk

    begin
        ?dup
    while                           \ addr lnk
        \ Check link.
        2dup =                      \ addr lnk bool
        if
            2drop
            true
            exit
        then

        \ Check structinfo.
        dup link-get-data           \ addr lnk stkinf
        #2 pick =                   \ addr lnk bool
        if
            2drop
            true
            exit
        then

        link-get-next
    repeat
                                    \ addr
    drop
    false
;

\ Print out addresses that are still in use,
\ except those in the structinfo-list-store.
\ Run like: <struct name>-mma .mma-in-use-except
\ Returns a count of printed addresses.
: .mma-in-use-except ( mma-addr -- )

    \ Setup for loop.
    dup mma-get-item-size swap      \ size mma
    dup _mma-get-stack swap         \ size stack mma
    dup _mma-get-end-addr swap      \ size stack end mma

    _mma-get-array                  \ size stack end next-item

    begin
        2dup <>
    while
        dup                         \ size stack end item item
        #3 pick                     \ size stack end item item stack
        stack-in                    \ size stack end item flag
        ifnot
            dup structinfo-list-store-using-addr?
            ifnot                   \ size stack end item
                cr dup ." In use: " #4 pick dump
            then
        then

        #3 pick                     \ size stack end item size
        +                           \ size stack end next-item
    repeat
    cr
    \ Clear stack
    2drop 2drop
;

\ Check all project struct instances are deallocated.
\ A lost higher-level struct instance will also complain about struct instances it contains.
: structinfo-list-project-deallocated ( snf-lst0 -- )
    \ Check args.
    assert( tos is-structinfo-list? )
    \ cr ." structinfo-list-project-deallocated" cr

    \ Init error flag.
    0                                           \ snf-lst0 flg
    over list-get-links                         \ snf-lst0 flg snf-link

    begin
        ?dup
    while
        dup link-get-data                       \ snf-lst0 flg snf-link snfx
        dup structinfo-get-mma                  \ snf-lst0 flg snf-link snfx snf-mma
        swap structinfo-get-inst-id             \ snf-lst0 flg snf-link snf-mma snf-id
        case
            \ Handle lists, except the list defining structinfo-list-store.
            #17971  of
                        dup mma-in-use          \ snf-lst0 flg snf-link snf-mma in-use
                        1 <> if
                            cr ." List instances not fully deallocated" cr
                            .mma-in-use-except  \ snf-lst0 flg snf-link
                            nip true swap
                        else
                            drop
                        then
                    endof
            \ Handle links, except the links in structinfo-list-store.
            #17137  of
                        dup mma-in-use          \ snf-lst0 flg snf-link snf-mma in-use
                        #4 pick                 \ snf-lst0 flg snf-link snf-mma in-use snf-lst0
                        list-get-length         \ snf-lst0 flg snf-link snf-mma in-use lst-len
                        <> if
                            cr ." Link instances not fully deallocated" cr
                            .mma-in-use-except
                            nip true swap
                        else
                            drop
                        then
                    endof
            \ Handle structinfo, except the instances in structinfo-list-store.
            #53731  of
                        dup mma-in-use          \ snf-lst0 flg snf-link snf-mma in-use
                        #4 pick                 \ snf-lst0 flg snf-link snf-mma in-use snf-lst0
                        list-get-length         \ snf-lst0 flg snf-link snf-mma in-use lst-len
                        <> if
                            cr ." structinfo instances not fully deallocated" cr
                            .mma-in-use-except
                            nip true swap
                        else
                            drop
                        then
                    endof
            \ Handle other structs.
                                            \ snf-lst0 flg snf-link snf-mma snf-id
            over mma-in-use                 \ snf-lst0 flg snf-link snf-mma snf-id u
            0<> if
                #2 pick link-get-data
                structinfo-get-name cr type space ." instances not fully deallocated" cr
                swap .mma-in-use
                rot drop true -rot
            else
                drop
            then
        endcase

        link-get-next
    repeat
                                    \ snf-lst flg
    if
        cr ." Memory leaks found!" abort
    else
        cr ." No memory leaks."
    then

    drop
    assert-forth-stack-empty
;

' structinfo-list-project-deallocated to structinfo-list-project-deallocated-xt

\ Free heap of all mm_arrays.
: structinfo-list-free-heap ( snf-lst0 -- )
    \ Check args.
    assert( tos is-structinfo-list? )

    \ Init count.
    dup list-get-length swap                \ cnt snf-lst0
    list-get-links                          \ cnt snf-link

    \ Gather all mm array addresses.
    begin
        ?dup
    while
        dup link-get-data                   \ cnt snf-link snfx
        structinfo-get-mma                  \ cnt snf-link snf-mma
        -rot                                \ snf-mma cnt snf-link

        link-get-next
    repeat

    \ Free each mm array.
                                            \ mma ... mma cnt
    0 do
        mma-free
    loop
;

\ Push a structinfo instance, insure no duplicat id.
: structinfo-list-push-end ( snf1 snf-lst0 -- )
    \ Check args.
    assert( tos is-structinfo-list? )
    assert( nos is-structinfo? )

    \ Check for duplicate struct id.
    [ ' structinfo-ids-eq? ] literal    \ snf1 snf-lst0 xt
    #2 pick #2 pick                     \ snf1 snf-lst0 xt snf1 snf-lst1
    list-member?                        \ snf1 snf-lst0 bool
    abort" structinfo-list-push-end: Duplicat struct id?"

    list-push-end-struct
;

\ Push a structinfo instance, insure no duplicat id.
: structinfo-list-push ( snf1 snf-lst0 -- )
    \ Check args.
    assert( tos is-structinfo-list? )
    assert( nos is-structinfo? )

    \ Check for duplicate struct id.
    [ ' structinfo-ids-eq? ] literal    \ snf1 snf-lst0 xt
    #2 pick #2 pick                     \ snf1 snf-lst0 xt snf1 snf-lst1
    list-member?                        \ snf1 snf-lst0 bool
    abort" structinfo-list-push: Duplicate struct id?"

    list-push-struct
;

\ Return true if an number/address refers to a strcut.
: is-struct? ( addr -- bool )
    get-first-word              \ w t | f
    if
        structinfo-list-store   \ w snf-lst
        structinfo-list-find    \ snf t | f
        if
            drop
            true
        else
            false
        then
    else
        false
    then
;

' is-struct? to is-struct?-xt

\ Return a structinfo instance for an address, if its a struct instance.
: get-structinfo ( addr -- snf t | f )
    get-first-word              \ w t | f
    if
        structinfo-list-store   \ w snf-lst
        structinfo-list-find    \ snf t | f
    else
        false
    then
;

\ Print a list of structures.
: structinfo-list-print-struct-list ( lst0 -- )
    \ Check args.
    assert( tos is-list? )

    ." ("

    list-get-links                      \ lst-link
    begin
        ?dup
    while
        dup link-get-data               \ lst-link data
        dup is-list?
        if
            recurse

            link-get-next
            dup 0<> if space then
        else
            dup get-structinfo              \ lst-link data, snf t | f
            if                              \ lst-link data snf
                \ Print a struct instance.
                structinfo-get-print-xt     \ lst-link data xt
                execute                     \ lst-link

                link-get-next
                dup 0<> if space then
            else                            \ lst-link data
                \ Print a number.
                .
                link-get-next
            then
        then
    repeat
    ." )"
;

' structinfo-list-print-struct-list to structinfo-list-print-struct-list-xt

\ Deallocate a list of structures.
: structinfo-list-deallocate-struct-list ( lst0 -- )
    \ Check args.
    assert( tos is-list? )

    dup struct-get-use-count                \ lst0 uc
    dup 0< abort" structinfo-list-deallocate-struct-list: Invalid use count"

    #2 <                                    \ lst0 bool
    if
        dup list-get-links                  \ lst0 lst-link
        begin
            ?dup
        while
            dup link-get-data               \ lst0 lst-link link-data

            dup get-structinfo              \ lst0 lst-link link-data, snf t | f
            if
                \ Deallocate struct instance.
                \ space 2dup structinfo-get-print-xt execute
                structinfo-get-deallocate-xt    \ lst0 lst-link link-struct xt
                execute                     \ lst0 lst-link
            else
                \ Just a number.            \ lst0 lst-link u
                drop
            then

            link-get-next
        repeat
                                            \ lst0
        list-deallocate
    else                                    \ lst0
        struct-dec-use-count
    then
;

' structinfo-list-deallocate-struct-list to structinfo-list-deallocate-struct-list-xt

\ Return a struct instance from a string.
: structinfolist-interpret-string ( c-addr u lst0 -- inst t | f )
    \ Check args.
    assert( tos is-structinfo-list? )

    list-get-links                      \ c-addr u link

    begin
        ?dup
    while
        dup link-get-data               \ c-addr u link snfx
        structinfo-get-from-string-xt   \ c-addr u link xt
        [ ' noop ] literal              \ c-addr u link xt xt-nop
        over =                          \ c-addr u link xt bool
        if
            drop                        \ c-addr u link
        else                            \ c-addr u link xt
            #3 pick swap                \ c-addr u link c-addr xt
            #3 pick swap                \ c-addr u link c-addr u xt
            execute                     \ c-addr u link, inst t | f
            if                          \ c-addr u link inst
                2nip                    \ link inst
                nip                     \ inst
                true
                exit
            then
        then
        link-get-next
    repeat

                                        \ c-addr u
    2drop
    false
;

\ Return true if two items are equal.
: structinfo-list-items-eq? ( itm1 itm0 -- bool )
    \ Handle the possibility of integers instead of structs.

    \ Check numeric equality, works for integers and struct addresses.
    2dup =
    if
        2drop true
        \ cr ." exit 1"
        exit
    then

    \ Get first word of itm1.
    over get-first-word         \ itm1 itm0, id1 t | f ( could be an integer )
    ifnot
        \ If its an integer, it already failed the numeric test, else I don't know what it is.
        2drop false
        \ cr ." exit 2"
        exit
    then

    \ Get first word of itm0.
    over get-first-word         \ itm1 itm0 id1, id0 t | f ( could be an integer )
    ifnot
        \ If its an integer, it already failed the numeric test, else I don't know what it is.
        2drop false
        \ cr ." exit 3"
        exit
    then

    \ We should be dealing with structs at this point.

    \ Check kind of structs.    \ itm1 itm0 id1 id0
    over =                      \ itm1 itm0 bool
    ifnot
        2drop false
        \ cr ." exit 4"
        exit
    then

    \ Check <struct>s-eq?
    structinfo-list-store       \ itm1 itm0 id1 snf-lst
    structinfo-list-find        \ itm1 itm0, snfx t | f
    ifnot
        \ Can't find info on an id.
        2drop false
        \ cr ." exit 5"
        exit
    then

    \ Get <struct>s-eq? xt.
    structinfo-get-eq-xt        \ itm1 itm0 eq-xt

    \ Check for noop xt.
    dup [ ' noop ] literal =    \ itm1 itm0 eq-xt bool
    if
        drop 2drop false
        \ cr ." exit 6"
        exit
    then

    \ Test the two structs.
    execute                     \ bool
    \ cr ." structinfo-list-items-eq?: end " .s
;



