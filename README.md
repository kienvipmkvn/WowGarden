# 🌱 Plan Care - Smart Plant Care Application

Plan Care is a comprehensive plant care application that combines modern technology with gardening expertise to help users maintain healthy plants and gardens. The application features AI-powered plant diagnosis, blockchain-based plant NFTs, and gamification elements to make plant care engaging and rewarding.

## 🚀 Features

### Core Features
- User account management and garden customization
- Virtual garden with detailed plant tracking
- Real-time weather integration
- Smart notifications for plant care
- Plant growth monitoring and health tracking

### AI-Powered Features
- Plant disease diagnosis
- Care recommendations
- Smart chatbot assistance
- Growth predictions

### Blockchain Integration
- Plant NFTs minting
- Digital plant ownership
- Marketplace for plant trading
- Token rewards system

### Social & Gamification
- Experience points (XP) system
- Achievement badges
- Leaderboards
- Social sharing and community features

## 🛠️ Technology Stack

### Frontend
- Angular 18 (Single Page Application)

### Backend
- ASP.NET Core 8 Web API (Microservice Architecture)
- Python-based AI microservices (Flask/FastAPI)

### Database & Storage
- MySQL (Docker container with persistent volume)
- IPFS for plant images and NFT metadata

### Blockchain
- Polygon network
- Solidity smart contracts
- Web3.js/ethers.js integration
- MetaMask wallet support

### DevOps
- Docker containerization
- GitHub Actions/Azure DevOps CI/CD
- Kubernetes (optional for scaling)

## 🏗️ Architecture

The application follows a microservice architecture with the following components:

- **API Gateway**: Entry point for frontend communication
- **User Service**: Handles authentication and user management
- **Plant Service**: Manages plant data and care tracking
- **Notification Service**: Handles alerts and reminders
- **AI Service**: Integrates with Python-based AI microservices
- **Gamification Service**: Manages XP, badges, and leaderboards
- **Blockchain Service**: Handles NFT minting and token transfers
- **Analytics Service**: Provides admin dashboard and usage tracking

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK
- Node.js and npm
- Docker and Docker Compose
- Python 3.8+
- MetaMask wallet (for blockchain features)

### Installation

1. Clone the repository
```bash
git clone [repository-url]
cd plan-care
```

2. Set up the development environment
```bash
# Start the database and message queue
docker-compose up -d

# Install backend dependencies
cd backend
dotnet restore

# Install frontend dependencies
cd ../frontend
npm install
```

3. Configure environment variables
- Copy `.env.example` to `.env`
- Update the configuration values

4. Run the application
```bash
# Start backend services
cd backend
dotnet run

# Start frontend
cd ../frontend
npm start
```

## 📝 License

[Add your license information here]

## 🤝 Contributing

[Add contribution guidelines here]

## 📞 Support

[Add support information here] 