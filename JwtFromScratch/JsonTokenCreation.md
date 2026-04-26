```mermaid
graph TD
    A[Start: Define Claims & Secret] 
    --> B[Step 1: Header Serialization]
    B --> C[Base64Url Encode Header]
    
    A --> D[Step 2: Payload Serialization]
    D --> E[Base64Url Encode Payload]
    
    C --> F[Step 3: Concatenate Header.Payload]
    E --> F
    
    F --> G[Step 4: Cryptographic Signing]
    H[Secret Key] --> G
    
    G --> I[Base64Url Encode Signature]
    
    C --> J[Step 5: Final Assembly]
    E --> J
    I --> J
    
    J --> K[Result: Header.Payload.Signature]