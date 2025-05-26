## 🪙 Step 3: Blockchain Features

### 🎯 Goal
Enable ownership, trading, and collectibles via NFT and token integration.

### 📦 Blockchain Modules

1. **NFT Plant Service**
   - Each mature plant can be minted as an ERC-721 NFT
   - Metadata includes species, growth history, traits
   - Image & metadata stored on IPFS (Pinata or Filecoin)
   - Smart contract: ERC-721 on Polygon
   - Endpoint: `/nft/mint/:plantId`

2. **Token Service**
   - In-game currency: $GARDEN (ERC-20 token)
   - Rewards for care activities, trading, and achievements
   - Token utilities: buying seeds, fertilizers, rare NFTs
   - Staking functionality for passive rewards
   - Smart contract: ERC-20 on Polygon
   - Endpoint: `/token/transfer`, `/token/balance/:userWallet`

3. **Breeding Service**
   - Combine two NFT plants to create a new one
   - Uses smart contract with trait inheritance logic
   - Requires $GARDEN token to breed
   - Endpoint: `/nft/breed/:parent1Id/:parent2Id`

4. **Marketplace Service**
   - List NFT plants for sale (fixed or auction pricing)
   - Buy/sell using ETH or $GARDEN
   - Integrated with MetaMask for wallet actions
   - Endpoint: `/market/list`, `/market/buy/:nftId`

5. **Airdrop Service**
   - Rewards users with $GARDEN or rare plants for activity
   - Periodic seasonal airdrops based on achievements
   - Endpoint: `/airdrop/claim`

### 📦 Tools
- **MetaMask**: Wallet connection in Angular frontend
- **Polygon**: For low-cost smart contract operations
- **ethers.js**: Interact with contracts from Angular
- **IPFS**: For storing NFT assets & metadata

### 🔐 Smart Contract Standards
- ERC-721 for NFTs (plants)
- ERC-20 for in-game token ($GARDEN)
- Custom contracts for breeding and marketplace logic
