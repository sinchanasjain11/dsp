class SongNode :
    def __init__(self, song_name):
        self.song_name = song_name
        self.next = None
        self.prev = None

class Playlist :
    def __init__(self):
        self.head = None
        self.tail = None
        self.current_song = None

    def add_song(self, song_name):
        new_song = SongNode(song_name)
        if not self.head:
            self.head = new_song
            self.tail = new_song
            self.current_song = new_song
            print(f"🎶 Added to Playlist: {song_name}")
        else:
            self.tail.next = new_song
            new_song.prev = self.tail
            self.tail = new_song
            print(f"🎶 Added to Playlist: {song_name}")

    def delete_song(self, song_name):
        current = self.head
        while current:
            if current.song_name == song_name:
                if current.prev:
                    current.prev.next = current.next
                else:
                    self.head = current.next

                if current.next:
                    current.next.prev = current.prev
                else:
                    self.tail = current.prev

                if current == self.current_song:
                    self.current_song = current.next

                del current
                print(f"❌ '{song_name}' has been deleted from your playlist.")
                return

            current = current.next

        print(f"🔍 '{song_name}' not found in the playlist!")

    def next_song(self):
        if self.current_song and self.current_song.next:
            self.current_song = self.current_song.next
            print(f"▶️ Now playing: {self.current_song.song_name}")
        else:
            print("⛔ No next song available.")

    def previous_song(self):
        if self.current_song and self.current_song.prev:
            self.current_song = self.current_song.prev
            print(f"◀️ Now playing: {self.current_song.song_name}")
        else:
            print("⛔ No previous song available.")

    def show_playlist(self):
        if not self.head:
            print("🎧 Playlist is empty. Add some songs to get started!")
            return
        print("🎵 Current Playlist:")
        current = self.head
        while current:
            print(f"🎶 {current.song_name}")
            current = current.next

    def play_current_song(self):
        if self.current_song:
            print(f"🎧 Now playing: {self.current_song.song_name}")
        else:
            print("⛔ No song is currently playing.")

# Example usage
playlist = Playlist()

# Interactive Menu
while True:
    print("\n--- Music Playlist Menu ---")
    print("1. Add Song")
    print("2. Delete Song")
    print("3. Next Song")
    print("4. Previous Song")
    print("5. Show Playlist")
    print("6. Play Current Song")
    print("7. Exit")

    choice = input("Enter your choice (1-7): ")

    if choice == '1':
        song_name = input("Enter the song name to add: ")
        playlist.add_song(song_name)
    elif choice == '2':
        song_name = input("Enter the song name to delete: ")
        playlist.delete_song(song_name)
    elif choice == '3':
        playlist.next_song()
    elif choice == '4':
        playlist.previous_song()
    elif choice == '5':
        playlist.show_playlist()
    elif choice == '6':
        playlist.play_current_song()
    elif choice == '7':
        print("🎶 Goodbye! See you next time!")
        break
    else:
        print("❗ Invalid choice, please try again.")