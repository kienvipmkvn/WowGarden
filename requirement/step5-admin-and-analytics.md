## 📊 Step 5: Admin & Analytics Dashboard

### 🎯 Goal
Provide insights, control, and management features for app administrators.

### 📦 Features

1. **User Analytics**
   - Daily active users
   - New registrations by date
   - Most popular plant species
   - Endpoint: `/admin/analytics/users`

2. **Plant Analytics**
   - Number of plants per species
   - Growth stage distribution
   - Top performing users (by plant health or maturity)
   - Endpoint: `/admin/analytics/plants`

3. **AI Usage Monitoring**
   - Track diagnosis, chat assistant, recommendation queries
   - API call volume, response success/failure
   - Endpoint: `/admin/analytics/ai`

4. **Token Economy Dashboard**
   - Circulating supply of $GARDEN
   - Transaction volume
   - Active wallet count
   - Airdrop participation
   - Endpoint: `/admin/analytics/blockchain`

5. **Admin Controls**
   - Ban/unban users
   - Feature toggle (enable/disable AI, blockchain)
   - Manually mint NFTs or assign rewards
   - Endpoint: `/admin/user/ban/:userId`, `/admin/feature-toggle`

### 💾 Database Tables
- `AdminActions`: id, admin_id, action_type, target_id, timestamp
- `AnalyticsLogs`: id, category, value, recorded_at
- `FeatureToggles`: id, feature_key, is_enabled, updated_at

### 🧩 Notes
- Role-based access for admin panel
- Frontend admin dashboard can be separate Angular app/module
- Secure with strong auth & audit logs
