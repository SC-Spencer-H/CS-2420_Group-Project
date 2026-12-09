# CS-2420 Group Project

### Members
Spencer Harston & Travis Chapman  
### Topic
Library Checkout System

## Running the Program
1. Type "dotnet run --project Main" in the terminal
2. The menu options are listed at the top
3. Type "2" to add yourself as a member and note your member ID
4. Type "7" to see all books or "3" to find a specific book by book ID
5. Type "4" to borrow a book you're interested in, and "5" to return it when you're done
6. If you want a new book added, type "1" and fill out the title, author, and book ID
7. Overdue books are listed under "9". Type "8" to advance one day.
8. Type "0" to exit the program

## Data Structures

### AVL Tree
- Books are stored in a balanced AVL tree for quick retrieval by ID
- O(log n) for search, insert, and delete, compared to O(n) for the worst case of an unbalanced plain BST
### Hash Map
- Members are stored in a hash map for quick access and to prevent duplicates
- O(1) on average for set and get thanks to hashing, as long as too many keys don't end up in the same bucket
### Stack
- Recently viewed books are stored in a stack so members can see their history
- O(1) push and pop when averaged over resizing
### Queue
- Each book has a waitlist stored as a queue so waiting members can check out immediately after return
- O(1) enqueue and dequeue as long as a pointer to the last item is stored
### Insertion Sort
- The overdue report is sorted with insertion sort since it is short and already close to sorted
- O(n) when nearly sorted, O(n^2) otherwise

## Division of Work

### Spencer
- AVL tree
- Hash map
- Book and member classes
- Main menu

### Travis
- Queue
- Stack
- Insertion sort
- Borrow and return methods