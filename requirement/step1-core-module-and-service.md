## 🪴 Step 1: Core Modules & Services

### 🎯 Goal
Set up basic plant care functionality with user accounts and a virtual garden.

### 📦 Microservices

1. **User Service**
   - JWT-based registration and login
   - Profile and avatar management
   - Garden theme preferences

2. **Plant Service**
   - CRUD operations for plant entities
   - Attributes: species, growth stage, health, timestamps (lastWatered, lastFertilized)
   - Periodic growth updates via background jobs or cron tasks

3. **Weather Service**
   - Generates simulated or real weather data per garden
   - Weather parameters: sunlight, rain, temperature

4. **Notification Service**
   - Scheduled reminders for plant care
   - Email and in-app notifications

### 💾 Database Tables

- `Users`
  - id, email, password_hash, display_name, avatar_url, preferences

- `Plants`
  - id, user_id, species, growth_stage, health, planted_at, last_watered, last_fertilized

- `WeatherData`
  - id, user_id, date, sunlight, rain, temperature

- `UserNotifications`
  - id, user_id, message, is_read, created_at

### 🔄 Interactions
- Weather and plant services share data via API or message queue
- Notification service listens for updates from plant service to send reminders

### 🔐 Security
- Use role-based authorization in User Service
- Rate-limit public APIs
