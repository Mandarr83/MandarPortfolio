# MandarPortfolio.Web — Frontend

## Setup Instructions

### 1. Place your photo
Put your photograph at:
```
assets/images/mandar-photo.jpg
```
(If missing, "MS" initials will show as fallback)

### 2. Resume is already included
Your resume PDF is at `assets/resume/Mandar_Salunke_Resume.pdf`

### 3. Make sure Backend API is running
The frontend fetches Education, Skills, and Projects from:
```
http://localhost:5000/api
```
Start the backend first:
```bash
cd MandarPortfolio.API
dotnet run
```

### 4. Open with Live Server
1. Open this folder in VS Code
2. Install "Live Server" extension (by Ritwick Dey) if not already installed
3. Right-click `index.html` → "Open with Live Server"
4. Opens at http://127.0.0.1:5500

### File Structure
```
MandarPortfolio.Web/
├── index.html              ← Main page (4 sections)
├── css/
│   └── style.css           ← Space theme + responsive styles
├── js/
│   ├── starfield.js        ← Animated star background
│   └── app.js              ← API calls + DOM rendering
└── assets/
    ├── images/
    │   └── mandar-photo.jpg  ← YOUR PHOTO HERE
    └── resume/
        └── Mandar_Salunke_Resume.pdf
```

### Changing API URL
If your backend runs on a different port, edit `js/app.js` line 7:
```javascript
const API_BASE_URL = 'http://localhost:5000/api';
```
