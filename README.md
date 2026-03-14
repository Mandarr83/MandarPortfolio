# 🚀 Mandar Salunke — Space Portfolio

Full-stack portfolio: **ASP.NET Core Web API** + **MongoDB Atlas** + **Space-themed Frontend**  
Deployed as a single app on **Render.com** — one URL serves everything.

---

## 📁 Project Structure

```
MandarPortfolio/
├── build.sh                             # Render build script (installs .NET + publishes)
├── start.sh                             # Render start script (runs the app)
├── MandarPortfolio.API/
│   ├── Controllers/                     # REST API endpoints
│   ├── Models/                          # MongoDB document models
│   ├── Services/                        # Database operations
│   ├── Data/SeedData.cs                 # Auto-populates DB from resume
│   ├── wwwroot/                         # Frontend (HTML/CSS/JS/Bootstrap)
│   │   ├── index.html
│   │   ├── css/style.css
│   │   ├── js/starfield.js             # Animated star background
│   │   ├── js/app.js                   # API calls & rendering
│   │   └── assets/
│   │       ├── images/mandar-photo.jpg  # ← YOUR PHOTO HERE
│   │       └── resume/Mandar_Salunke_Resume.pdf
│   ├── Program.cs                       # Entry point
│   └── appsettings.json
```

---

## 🌐 COMPLETE FREE DEPLOYMENT GUIDE

Total time: ~15 minutes | Cost: ₹0

---

### STEP 1: MongoDB Atlas — Free Cloud Database (5 min)

**1.1)** Open **https://www.mongodb.com/cloud/atlas/register**  
   → Sign up with Google or Email (completely free)

**1.2)** After login, click **"Build a Database"**  
   → Select **M0 FREE** (the free tier — 512MB storage)  
   → Cloud Provider: **AWS**  
   → Region: **Mumbai (ap-south-1)** (closest to you)  
   → Cluster Name: `Cluster0` (default is fine)  
   → Click **"Create Deployment"**

**1.3)** Create Database User:  
   → Username: `mandar` (or anything you want)  
   → Password: Click **"Autogenerate Secure Password"**  
   → ⚠️ **COPY THIS PASSWORD AND SAVE IT** (you'll need it later!)  
   → Click **"Create Database User"**

**1.4)** Choose Connection Method:  
   → Click **"Choose a connection method"**  
   → Select **"Drivers"**  
   → You'll see a connection string like:
   ```
   mongodb+srv://mandar:<password>@cluster0.abc123.mongodb.net/?retryWrites=true&w=majority&appName=Cluster0
   ```
   → **Replace `<password>`** with the actual password you saved  
   → **COPY THIS FULL STRING** — you'll paste it in Render

**1.5)** Allow All IPs (so Render can connect):  
   → Go to **"Network Access"** in the left sidebar  
   → Click **"Add IP Address"**  
   → Click **"ALLOW ACCESS FROM ANYWHERE"** (adds `0.0.0.0/0`)  
   → Click **"Confirm"**

✅ **MongoDB Atlas is ready!** You have a connection string like:  
`mongodb+srv://mandar:MyPassword123@cluster0.abc123.mongodb.net/?retryWrites=true&w=majority&appName=Cluster0`

---

### STEP 2: Push to GitHub (3 min)

**2.1)** Go to **https://github.com** → Click **"+"** → **"New Repository"**  
   → Name: `mandar-portfolio`  
   → Keep it **Public**  
   → Do NOT add README (we already have one)  
   → Click **"Create Repository"**

**2.2)** Open terminal in your project folder and run:

```bash
cd MandarPortfolio
git init
git add .
git commit -m "Initial commit - Space Portfolio"
git branch -M main
git remote add origin https://github.com/YOUR_USERNAME/mandar-portfolio.git
git push -u origin main
```

✅ **Code is on GitHub!**

---

### STEP 3: Deploy on Render.com (5 min)

**3.1)** Go to **https://render.com** → Click **"Get Started for Free"**  
   → Sign up with **GitHub** (easiest — it auto-connects your repos)

**3.2)** From the Dashboard, click **"New +"** → **"Web Service"**

**3.3)** Connect Repository:  
   → You'll see your GitHub repos listed  
   → Find **`mandar-portfolio`** and click **"Connect"**

**3.4)** Configure the Service — fill in these fields:

| Field              | What to Enter                           |
|--------------------|-----------------------------------------|
| **Name**           | `mandar-portfolio`                      |
| **Region**         | `Singapore (Southeast Asia)` (closest)  |
| **Branch**         | `main`                                  |
| **Runtime**        | **`Custom`** ← IMPORTANT: Don't select Docker |
| **Build Command**  | `chmod +x build.sh && ./build.sh`       |
| **Start Command**  | `chmod +x start.sh && ./start.sh`       |
| **Instance Type**  | **Free** ← Select this!                |

**3.5)** Scroll down to **"Environment Variables"** section → Click **"Add Environment Variable"** twice:

| Key                           | Value                                                |
|-------------------------------|------------------------------------------------------|
| `MONGODB_CONNECTION_STRING`   | *(paste your full Atlas connection string from Step 1.4)* |
| `MONGODB_DATABASE_NAME`       | `MandarPortfolioDB`                                  |

**3.6)** Click **"Deploy Web Service"**

**3.7)** Wait for deployment (~3-5 minutes). You'll see build logs flowing.  
   When it says **"Your service is live"**, you'll get a URL like:
   ```
   https://mandar-portfolio.onrender.com
   ```

✅ **Your portfolio is LIVE!** Share this URL with anyone!

---

### STEP 4: Add Your Photo

**4.1)** Place your photo at:
```
MandarPortfolio/MandarPortfolio.API/wwwroot/assets/images/mandar-photo.jpg
```

**4.2)** Push to GitHub:
```bash
git add .
git commit -m "Add profile photo"
git push
```

**4.3)** Render detects the push and **auto-redeploys** (takes 2-3 min)

✅ **Photo appears on your live site!**

---

## 🧪 Run Locally (For Development)

```bash
# Set environment variables (PowerShell)
$env:MONGODB_CONNECTION_STRING = "mongodb+srv://mandar:password@cluster0.abc123.mongodb.net/..."
$env:MONGODB_DATABASE_NAME = "MandarPortfolioDB"

# Or set environment variables (CMD)
set MONGODB_CONNECTION_STRING=mongodb+srv://mandar:password@cluster0.abc123.mongodb.net/...
set MONGODB_DATABASE_NAME=MandarPortfolioDB

# Run
cd MandarPortfolio.API
dotnet restore
dotnet run
```
Opens at **http://localhost:5000**

---

## ⚠️ Good to Know

| Topic | Detail |
|-------|--------|
| **Render Free Tier** | Spins down after 15 min idle. First visit after sleep takes ~30s. All visits after are instant. |
| **MongoDB Atlas Free** | 512MB storage — way more than enough for a portfolio |
| **Auto-Seed** | Database auto-populates with your resume data on first launch |
| **Auto-Deploy** | Every `git push` to `main` triggers automatic redeployment |
| **Custom Domain** | Render Dashboard → Settings → Custom Domains (free) |
| **Always On** | Upgrade to Render paid plan ($7/mo) to prevent spin-down |
