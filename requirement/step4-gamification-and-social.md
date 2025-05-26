## 🎮 Step 4: Gamification & Social Layer

### 🎯 Goal
Boost user engagement and community interaction through gamified elements and social sharing.

### 📦 Features

1. **XP System**
   - Users earn experience points (XP) for watering, growing, trading, and achievements
   - Leveling system with thresholds (e.g., Level 1: 0-100 XP)
   - Endpoint: `/xp/add`, `/xp/level/:userId`

2. **Badges**
   - Unlockable badges for milestones (e.g., "Grew 10 plants", "First NFT minted")
   - Visual representations shown on profile
   - Endpoint: `/badges/unlock/:badgeId`, `/badges/list/:userId`

3. **Friends and Garden Visits**
   - Add friends, visit gardens, send kudos or emojis
   - View top plants in a friend’s garden
   - Endpoint: `/friends/add`, `/garden/visit/:friendId`

4. **Leaderboard**
   - Ranked lists based on XP, NFT value, number of rare plants
   - Filters for daily, weekly, all-time
   - Endpoint: `/leaderboard/top10?type=xp`

### 💾 Database Tables
- `UserXP`: id, user_id, xp, level, updated_at
- `Badges`: id, name, description, image_url, condition
- `UserBadges`: id, user_id, badge_id, earned_at
- `Friends`: id, user_id, friend_id, status
- `GardenVisits`: id, visitor_id, visited_id, timestamp
- `LeaderboardStats`: id, user_id, metric_type, metric_value, timestamp

### 📌 Notes
- Badge and XP triggers should be event-driven (e.g., listen to plant growth, NFT mint events)
- Leaderboard can be cached and updated periodically for performance
