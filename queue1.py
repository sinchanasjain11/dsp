class Queue:
    def __init__(self):
        self.queue = []

    def enqueue(self, item):
        self.queue.append(item)
        print(f"Enqueued: {item}")

    def dequeue(self):
        if self.is_empty():
            return "Queue is empty"
        return f"Dequeued: {self.queue.pop(0)}"

    def is_empty(self):
        return len(self.queue) == 0

    def size(self):
        return len(self.queue)

    def display(self):
        print("Queue:", self.queue)


# Main Program
q = Queue()
q.enqueue(int(input("Enter element 1: ")))
q.enqueue(int(input("Enter element 2: ")))
q.enqueue(int(input("Enter element 3: ")))

q.display()
print("Size:", q.size())
print("Is Empty:", q.is_empty())
print(q.dequeue())
q.display()