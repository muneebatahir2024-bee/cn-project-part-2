
## Computer Networks — Part 2 (`CampusTrace`)

- **Endpoints:** `127.0.0.1:5007` (loopback)
- **Run Commands:**
  - Server: `cd Campustrace/Campustrace.server && dotnet run`
  - Client: `cd Campustrace/Campustrace.client && dotnet run`
- **Protocol & Responses:**
  - `REPORT|<item>` -> `OK|SAVED|1`
  - `LIST` -> `ITEMS|<item>`
  - `EXIT` -> closes connection
  - Unknown commands (e.g., `ACTIVE`) -> `ERR|UNKNOWN_COMMAND`
- **Wireshark Loopback Capture (A7):**
  - File: `captures/campustrace_loopback.pcapng`
  - Filter: `tcp.port == 5007` (client ephemeral port `58984`)
  - Key frames: 3-way handshake (`172-174`), payload/responses (`175-190`), teardown (`194-197`)
- **Limitations & Contribution:**
  - Tested on a single machine over loopback (`127.0.0.1`).
  - Solo implementation and verification.
