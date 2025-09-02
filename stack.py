class Stack:
    def __init__(self):
        self.stack = []

    def push(self, item):
        self.stack.append(item)
        print(f"Pushed: {item}")

    def pop(self):
        if self.is_empty():
            return "Stack is empty"
        return f"Popped: {self.stack.pop()}"

    def peek(self):
        if self.is_empty():
            return "Stack is empty"
        return f"Top: {self.stack[-1]}"

    def is_empty(self):
        return len(self.stack) == 0

    def size(self):
        return len(self.stack)

    def display(self):
        print("Stack (top -> bottom):", self.stack[::-1])


# Main Program
s = Stack()
s.push(10)
s.push(20)
print(s.peek())
s.push(30)
print("Size:", s.size())
s.display()
print(s.pop())
print(s.peek())
s.display()