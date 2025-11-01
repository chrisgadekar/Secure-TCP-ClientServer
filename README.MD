## 🧠 TCP Client–Server Communication with AES Encryption (C#)

### 📘 Project Overview  
This project implements a **TCP Client–Server communication model** in **C#** where the client sends encrypted messages to the server using **AES encryption**.  
The server decrypts the message, processes it, and sends encrypted responses back to the client.

This demonstrates **socket programming**, **multi-threaded server handling**, and **secure data transfer** concepts.

---

### ⚙️ Features  
✅ TCP-based communication over port **5000**  
✅ **AES (Advanced Encryption Standard)** encryption & decryption  
✅ **Multi-threaded server** that handles multiple clients simultaneously  
✅ Server returns **timestamps or "EMPTY"** responses based on data sets  
✅ Clean error handling and console feedback  

---

### 🏗️ Project Structure  
```
TcpAssignment/
│
├── TcpServer/
│   ├── Program.cs            # Server main logic
│   ├── EncryptionHelper.cs   # AES encryption/decryption logic
│   └── TcpServer.csproj
│
├── TcpClient/
│   ├── Program.cs            # Client code to send/receive encrypted data
│   ├── EncryptionHelper.cs   # AES encryption/decryption logic (same as server)
│   └── TcpClient.csproj
```

---

### 🚀 How It Works

#### 🖥 Server (TcpServer)
1. Starts listening on **port 5000**  
2. Waits for client connections  
3. Decrypts received message (e.g., `SetA-Two`)  
4. Looks up predefined data sets  
5. Sends back timestamps equal to the mapped number  
6. Encrypts all responses before sending  

#### 💻 Client (TcpClient)
1. Connects to server using IP and port  
2. Encrypts user message  
3. Sends encrypted data to server  
4. Decrypts and displays server’s responses  

---

### 🧩 Sample Output

**Client:**
```
Enter server IP (use 127.0.0.1 if running locally): 127.0.0.1
Enter message (e.g., SetA-Two): SetA-Two
📩 Encrypted message sent to server.
Server response:
01-11-2025 11:46:55
01-11-2025 11:46:56
```

**Server:**
```
🔐 Encrypted Server started. Waiting for clients...
Client connected!
Decrypted message: SetA-Two
Sent: 01-11-2025 11:46:55
Sent: 01-11-2025 11:46:56
```

---

### 🔑 AES Configuration
Both client and server share the same key and IV:
```csharp
private static readonly string Key = "MySecretKey12345";   // 16 bytes
private static readonly string IV  = "MySecretIV123456";   // 16 bytes
```

---

### 🧠 Concepts Demonstrated
- TCP socket programming  
- Symmetric key encryption  
- Stream and byte array handling  
- Thread-based client handling  
- Network communication and synchronization  

---

### 🧰 Tools & Technologies
- **Language:** C# (.NET 8 SDK)  
- **Framework:** .NET Console Application  
- **IDE:** Visual Studio Code / Visual Studio 2022  

---

### 🏁 How to Run
1. **Open Terminal** in the project folder  
2. **Start the server:**
   ```bash
   cd TcpServer
   dotnet run
   ```
3. **Run the client:**
   ```bash
   cd TcpClient
   dotnet run
   ```
4. Use `127.0.0.1` as IP if running locally  

---


