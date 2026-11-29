
\ Constants.
 #4 constant num-bits
#15 constant all-bits
 #8 constant ms-bit

include globals.fs
include xtindirect.fs
include tools.fs
include tools2.fs
include mm_array.fs
include struct.fs
include link.fs
include list.fs
include structlist.fs
include structinfo.fs
include structinfolist.fs
include stackprint2.fs
include token.fs
include tokenlist.fs
include list2.fs
include region.fs
cs

\ Init array-stacks.
#101 link-mma-init
#102 list-mma-init
#010 structinfo-mma-init
#020 token-mma-init
#020 region-mma-init

\ Return true if two lists of mixed items, and lists, are equal.
\ This is meant to handle mixed type lists, and lists containing lists.
\ Order within a list does matter.
: struct-lists-eq-in-order? ( lst1 lst0 -- bool )
    \ Check args.
    assert( tos is-list? )
    assert( nos is-list? )

    \ Check lengths.
    over list-get-length    \ lst1 lst0 len1
    over list-get-length    \ lst1 lst0 len1 len0
    <>                      \ lst1 lst0 bool
    if
        2drop
        false
        exit
    then

    \ Check each list item.
    list-get-links          \ lst1 lst0-lnk
    swap list-get-links     \ lst0-lnk lst1-lnk

    begin
        ?dup
    while
        \ Check for sub-lists.
        over link-get-data  is-list?        \ lst0-lnk lst1-lnk bool
        if
            dup link-get-data  is-list?     \ lst0-lnk lst1-lnk bool
            if

                over link-get-data          \ lst0-lnk lst1-lnk itm0
                over link-get-data          \ lst0-lnk lst1-lnk itm0 itm1
                recurse                     \ lst0-lnk lst1-lnk bool
                ifnot
                    2drop
                    false
                    exit
                then
            else
                \ List and non-list.
                2drop
                false
                exit
            then
        else
            over link-get-data          \ lst0-lnk lst1-lnk itm0
            over link-get-data          \ lst0-lnk lst1-lnk itm0 itm1
            structinfo-list-items-eq?   \ lst0-lnk lst1-lnk bool
            ifnot
                2drop
                false
                exit
            then
        then

        link-get-next swap
        link-get-next swap
    repeat
                            \ lst0-lnk
    drop
    true
;

\ If both args are lists, recursively call to struct-lists-eq-any-order?
: struct-lists-eq-any-order2? ( lst1 lst0 -- bool )
    \ Check args.
    dup is-list?
    ifnot
        2drop
        false
        exit
    then

    over is-list?
    ifnot
        2drop
        false
        exit
    then

    struct-lists-eq-any-order?-xt execute
;

\ Return true if an item is a member of a list.
\ This is meant to handle mixed type lists, and lists containing lists.
: struct-list-member? ( item list -- flag )
    \ Check arg.
    assert( tos is-list? )

    list-get-links                                  \ item link
    begin
        ?dup
    while                                           \ item link
        dup link-get-data                           \ item link link-data
        #2 pick swap                                \ item link item link-data

        dup is-struct?-xt execute                   \ item link item link-data bool
        if
            over is-struct?-xt execute              \ item link item link-data bool
            if
                \ Both are structs.

                \ Check if they are the same struct.
                over struct-get-id                  \ item link item link-data id
                over struct-get-id                  \ item link item link-data id id
                =                                   \ item link item link-data bool
                if
                    \ They are the same struct types.
                    dup is-list?                    \ item link item link-data bool
                    if
                        struct-lists-eq-any-order2?     \ item link bool
                        if
                            2drop
                            true
                            exit
                        then
                    else
                        dup struct-get-id              \ item link item link-data id
                        structinfo-list-store           \ item link item link-data id snf-lst

                        structinfo-list-find            \ item link item link-data, snfx t | f
                        if
                            structinfo-get-eq-xt        \ item link item link-data xt
                            dup [ ' noop ] literal =    \ item link item link-data xt bool
                            if
                                2drop drop              \ item link
                            else
                                execute                 \ item link bool
                                if
                                    2drop
                                    true
                                    exit
                                then
                            then
                        else
                            2drop                       \ item link
                        then
                    then
                else
                    \ They are not the same struct types.
                    2drop                           \ item link
                then
            else
                \ One is a struct, one is not.
                2drop                               \ item link
            then
        else
            over is-struct?                         \ item link item link-data bool
            if
                \ One is a struct, one is not.
                2drop                               \ item link
            else
                \ None are a struct.
                =                                   \ item link bool
                if
                    2drop
                    true
                    exit
                then
            then
        then

        link-get-next                               \ item link-next
    repeat

    \ Cleanup, return.                              \ item
    drop
    false
;

\ Return true if two lists of mixed items, and lists, are equal.
\ This is meant to handle mixed type lists, and lists containing lists.
\ Order within a list does not matter.
: struct-lists-eq-any-order? ( lst1 lst0 -- bool )
    \ Check args.
    assert( tos is-list? )
    assert( nos is-list? )

    \ Check lengths.
    over list-get-length    \ lst1 lst0 len1
    over list-get-length    \ lst1 lst0 len1 len0
    <>                      \ lst1 lst0 bool
    if
        2drop
        false
        exit
    then

    \ Check each list item.
    list-get-links          \ lst1 lst0-lnk
    over list-get-links     \ lst1 lst0-lnk lst1-lnk

    begin
        ?dup
    while
        \ Check for sub-lists.
        over link-get-data                              \ lst1 lst0-lnk lst1-lnk itm0
        #3 pick                                         \ lst1 lst0-lnk lst1-lnk itm0 lst1
        struct-list-member?                             \ lst1 lst0-lnk lst1-lnk bool
        ifnot
            2drop drop
            false
            exit
        then

        link-get-next swap
        link-get-next swap
    repeat
                            \ lst1 lst0-lnk
    2drop
    true
;

' struct-lists-eq-any-order? to struct-lists-eq-any-order?-xt

\ Finish.
\ Init structinfo list.
list-new to structinfo-list-store
' noop      ' noop  ' noop      ' noop  ' link-deallocate ' .link s" Link" link-mma link-struct-id structinfo-new structinfo-list-store structinfo-list-push
' noop      ' noop  ' struct-lists-eq-any-order? ' noop  ' structinfo-list-deallocate-struct-list ' structinfo-list-print-struct-list s" List" list-mma list-struct-id structinfo-new structinfo-list-store structinfo-list-push-end
' noop      ' noop  ' noop      ' noop  ' structinfo-deallocate ' .structinfo s" StructInfo" structinfo-mma structinfo-struct-id structinfo-new structinfo-list-store structinfo-list-push-end

\ The list, link, and StructInfo structs allow for the creation of the structinfo-list-store,

' noop  ' noop  ' tokens-eq?    ' noop ' token-deallocate ' .token s" Token" token-mma token-struct-id structinfo-new structinfo-list-store structinfo-list-push-end
' noop  ' noop  ' regions-eq?   ' region-from-string ' region-deallocate ' .region s" Region" region-mma region-struct-id structinfo-new structinfo-list-store structinfo-list-push-end

: test-lists-eq

    \ Test 1, lists s/b equal, although not address identical.
    s" ( r1111 ( r0101 5 abc) (cde r0101))" list-from-string \ lst1  t | f
    invert abort" list2 from string failed?"
    cr cr ." lst1: " dup structinfo-list-print-struct-list

    s" ( r1111 ( r0101 5 abc) (cde r0101))" list-from-string \ lst1, lst2  t | f
    invert abort" list2 from string failed?"
    cr ." lst2: " dup structinfo-list-print-struct-list

    2dup struct-lists-eq-in-order?                          \ lst1 lst2 bool
    invert abort" lists not eq?"

    structinfo-list-deallocate-struct-list
    structinfo-list-deallocate-struct-list

    structinfo-list-store structinfo-list-project-deallocated

    cr ." test 1 ok, non-identical lists are equal, order matters."

    \ Test 2, lists s/b not equal.
    s" ( r1111 ( r0101 5 abc) (cde r0101))" list-from-string \ lst1  t | f
    invert abort" list2 from string failed?"
    cr cr ." lst1: " dup structinfo-list-print-struct-list

    s" ( r1111 ( r0101 5 abc) (cde r0111))" list-from-string \ lst1, lst2  t | f
    invert abort" list2 from string failed?"
    cr ." lst2: " dup structinfo-list-print-struct-list

    2dup struct-lists-eq-in-order?                          \ lst1 lst2 bool
    abort" lists eq?"

    structinfo-list-deallocate-struct-list
    structinfo-list-deallocate-struct-list

    structinfo-list-store structinfo-list-project-deallocated

    cr ." test 2 ok, list- are not equal, order matters."

    \ Test 3, lists s/b equal, although not address identical.
    s" ( r1111 ( r0101 5 abc) (cde r0101))" list-from-string \ lst1  t | f
    invert abort" list2 from string failed?"
    cr cr ." lst1: " dup structinfo-list-print-struct-list

    s" ( r1111 ( abc r0101 5) (r0101 cde))" list-from-string \ lst1, lst2  t | f
    invert abort" list2 from string failed?"
    cr ." lst2: " dup structinfo-list-print-struct-list

    2dup struct-lists-eq-any-order?                         \ lst1 lst2 bool
    invert abort" lists not eq?"

    structinfo-list-deallocate-struct-list
    structinfo-list-deallocate-struct-list

    structinfo-list-store structinfo-list-project-deallocated

    cr ." test 3 ok, lists are equal, order does not matter."

    \ Test 4, lists s/b not equal, although not address identical.
    s" ( r1111 ( r0101 5 abc) (cde r0101))" list-from-string \ lst1  t | f
    invert abort" list2 from string failed?"
    cr cr ." lst1: " dup structinfo-list-print-struct-list

    s" ( r1111 ( abc r0101 5) (r0001 cde))" list-from-string \ lst1, lst2  t | f
    invert abort" list2 from string failed?"
    cr ." lst2: " dup structinfo-list-print-struct-list

    2dup struct-lists-eq-any-order?                         \ lst1 lst2 bool
    abort" lists eq?"

    structinfo-list-deallocate-struct-list
    structinfo-list-deallocate-struct-list

    structinfo-list-store structinfo-list-project-deallocated

    cr ." test 4 ok, lists are not equal, order does not matter."
    cr
;

test-lists-eq
