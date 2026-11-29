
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
include region.fs
include regionlist.fs
include state.fs
include structinfo.fs
include structinfolist.fs
include stackprint2.fs
include name.fs
cs

\ Init array-stacks.
#101 link-mma-init
#102 list-mma-init
#010 structinfo-mma-init

\ Init structinfo list.
list-new to structinfo-list-store
' noop ' noop ' noop ' from-string-false ' link-deallocate ' .link s" Link" link-mma link-struct-id structinfo-new structinfo-list-store structinfo-list-push
' noop ' noop ' noop ' from-string-false ' structinfo-list-deallocate-struct-list ' structinfo-list-print-struct-list s" List" list-mma list-struct-id structinfo-new structinfo-list-store structinfo-list-push-end
' noop ' noop ' noop ' from-string-false ' structinfo-deallocate ' .structinfo s" StructInfo" structinfo-mma structinfo-struct-id structinfo-new structinfo-list-store structinfo-list-push-end

\ The list, link, and StructInfo structs allow for the creation of the structinfo-list-store,

#103 region-mma-init
' noop ' noop ' noop ' region-from-string ' region-deallocate ' .region s" Region" region-mma region-struct-id structinfo-new structinfo-list-store structinfo-list-push-end

#50 name-mma-init       \ Initialize name struct array.  name-mma is set.
' noop ' noop ' noop ' name-new ' name-deallocate ' .name s" Name" name-mma name-struct-id structinfo-new structinfo-list-store structinfo-list-push-end

list-new                \ lst0
list-new                \ lst0 lst1

#5 #6 region-new        \ lst0 lst1 region
over list-push-struct   \ lst0 lst1

s" Mary" name-new       \ lst0 lst1 name
over list-push-struct   \ lst0 lst1

over list-push-struct   \ lst0

list-new                \ lst0 lst1

#3 #7 region-new        \ lst0 lst1 region
over list-push-struct   \ lst0 lst1

s" Dan" name-new        \ lst0 lst1 name
over list-push-struct   \ lst0 lst1

over list-push-struct   \ lst0

s" Jerry" name-new      \ lst0 lst1 name
over list-push-struct   \ lst0 lst1

#5
over list-push          \ lst0 lst1

cr .stack-structs cr
cr cr ." list: "
dup structinfo-list-print-struct-list
cr
cr .stack-structs cr

\ Finish.
cr structinfo-list-store structinfo-list-print-memory-use cr

\ Deallocate remaining struct instances.
cr ." Deallocating ..."

\ project items deallocate
structinfo-list-deallocate-struct-list

cr structinfo-list-store structinfo-list-print-memory-use cr

structinfo-list-store structinfo-list-project-deallocated

\ Free heap memory before exiting.
cr ." Freeing heap memory"
structinfo-list-store structinfo-list-free-heap
cr
