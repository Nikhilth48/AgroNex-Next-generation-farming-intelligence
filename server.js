require('dotenv').config();
const express = require('express');
const cors = require('cors');
const bodyParser = require('body-parser');
const path = require('path');
const axios = require('axios');
const multer = require('multer');
const bcrypt = require('bcryptjs');
const jwt = require('jsonwebtoken');
const db = require('./services/dbService');
const JWT_SECRET = process.env.JWT_SECRET || 'farm-ai-secret-key';
// const sharp = require('sharp');
const fs = require('fs').promises;

const app = express();
const PORT = process.env.PORT || 8000;

// Middleware
app.use(cors());
app.use(bodyParser.json());
app.use(bodyParser.urlencoded({ extended: true }));
app.use(express.static(path.join(__dirname, 'client/dist')));
app.use(express.static('public'));

// Multer configuration for image uploads (use writable /tmp directory on Vercel)
const uploadDir = process.env.VERCEL ? '/tmp/uploads' : 'uploads/';
const upload = multer({ 
  dest: uploadDir,
  limits: { fileSize: 5 * 1024 * 1024 } // 5MB limit
});

// Import modules
const soilService = require('./services/soilService');
const weatherService = require('./services/weatherService');
const marketService = require('./services/marketService');
const cropRecommendation = require('./services/cropRecommendation');
const diseaseDetection = require('./services/diseaseDetection');
const translationService = require('./services/translationService');
const ragService = require('./services/ragService');
const costCalculator = require('./services/costCalculator');
const cropCalendar = require('./services/cropCalendar');
const fertilizerCalculator = require('./services/fertilizerCalculator');
const cropComparison = require('./services/cropComparison');

// Routes

// Auth Routes
app.post('/api/signup', async (req, res) => {
  try {
    const { name, email, password, location } = req.body;
    
    // Check if user exists
    const existing = await db.get('SELECT id FROM users WHERE email = ?', [email]);
    if (existing) return res.status(400).json({ error: 'User already exists' });

    // Hash password
    const hashedPassword = await bcrypt.hash(password, 10);
    
    // Create user
    const result = await db.run(
      'INSERT INTO users (name, email, password, location) VALUES (?, ?, ?, ?)',
      [name, email, hashedPassword, location]
    );

    res.json({ success: true, userId: result.id });
  } catch (error) {
    res.status(500).json({ error: error.message });
  }
});

app.post('/api/login', async (req, res) => {
  try {
    const { email, password } = req.body;
    
    const user = await db.get('SELECT * FROM users WHERE email = ?', [email]);
    if (!user) return res.status(401).json({ error: 'Invalid credentials' });

    const valid = await bcrypt.compare(password, user.password);
    if (!valid) return res.status(401).json({ error: 'Invalid credentials' });

    const token = jwt.sign({ id: user.id, email: user.email }, JWT_SECRET, { expiresIn: '7d' });
    
    res.json({ 
      success: true, 
      token, 
      user: { id: user.id, name: user.name, email: user.email, location: user.location } 
    });
  } catch (error) {
    res.status(500).json({ error: error.message });
  }
});

// Home route
app.get('/', (req, res) => {
  res.sendFile(path.join(__dirname, 'public', 'index.html'));
});

// Get soil data
app.post('/api/soil-data', async (req, res) => {
  try {
    const { latitude, longitude, language } = req.body;
    const soilDataResponse = await soilService.getSoilData(latitude, longitude);
    
    // Enhance with RAG recommendation if soil data is available
    if (soilDataResponse.success) {
      const context = { soil: soilDataResponse.data };
      const recommendation = await ragService.getChatResponse(
        "Based on this soil data (including Nitrogen, pH, and Moisture), what are the top 3 recommended crops? Also, provide specific advice on how to manage Nitrogen levels (e.g., fertilizers or organic methods) if they are not optimal.",
        context,
        language || 'en'
      );
      soilDataResponse.recommendation = recommendation;
    }
    
    res.json(soilDataResponse);
  } catch (error) {
    res.status(500).json({ error: error.message });
  }
});

// Reverse geocode route to get City, State, Country from latitude and longitude
app.post('/api/reverse-geocode', async (req, res) => {
  try {
    const { latitude, longitude } = req.body;
    if (latitude === undefined || longitude === undefined || latitude === null || longitude === null) {
      return res.status(400).json({ error: 'Latitude and Longitude are required' });
    }
    const lat = parseFloat(latitude);
    const lon = parseFloat(longitude);

    if (isNaN(lat) || isNaN(lon)) {
      return res.status(400).json({ error: 'Invalid coordinates provided' });
    }

    // Try BigDataCloud reverse geocode API (free client endpoint)
    try {
      const response = await axios.get(
        `https://api.bigdatacloud.net/data/reverse-geocode-client?latitude=${lat}&longitude=${lon}&localityLanguage=en`,
        { timeout: 4000 }
      );
      if (response.data) {
        const d = response.data;
        const city = d.city || d.locality || d.localityInfo?.informative?.[0]?.name || d.principalSubdivisionCode || 'Local Area';
        const state = d.principalSubdivision || 'State/Region';
        const country = d.countryName || 'Country';
        const formatted = [city, state, country].filter(Boolean).join(', ');
        return res.json({ success: true, city, state, country, formatted });
      }
    } catch (e) {
      // Try OpenStreetMap Nominatim API as secondary option
      try {
        const osmRes = await axios.get(
          `https://nominatim.openstreetmap.org/reverse?format=json&lat=${lat}&lon=${lon}`,
          { 
            headers: { 'User-Agent': 'FarmAI-CropRecommendation/1.0' },
            timeout: 4000 
          }
        );
        if (osmRes.data && osmRes.data.address) {
          const addr = osmRes.data.address;
          const city = addr.city || addr.town || addr.village || addr.suburb || addr.county || 'Local Area';
          const state = addr.state || addr.state_district || 'State/Region';
          const country = addr.country || 'Country';
          const formatted = [city, state, country].filter(Boolean).join(', ');
          return res.json({ success: true, city, state, country, formatted });
        }
      } catch (err2) {
        console.warn('Reverse geocoding external service warning:', err2.message);
      }
    }

    // Fallback location estimator if offline
    let city = 'Local Region';
    let state = 'State Region';
    let country = 'India';

    if (lat >= 28.4 && lat <= 28.9 && lon >= 76.9 && lon <= 77.4) {
      city = 'New Delhi'; state = 'Delhi'; country = 'India';
    } else if (lat >= 18.8 && lat <= 19.3 && lon >= 72.7 && lon <= 73.1) {
      city = 'Mumbai'; state = 'Maharashtra'; country = 'India';
    } else if (lat >= 12.8 && lat <= 13.2 && lon >= 77.4 && lon <= 77.8) {
      city = 'Bengaluru'; state = 'Karnataka'; country = 'India';
    } else if (lat >= 30.6 && lat <= 31.0 && lon >= 76.6 && lon <= 77.0) {
      city = 'Chandigarh'; state = 'Punjab'; country = 'India';
    } else {
      city = `Lat ${lat.toFixed(2)}°`;
      state = `Lon ${lon.toFixed(2)}°`;
      country = lat > 0 ? 'Northern Region' : 'Southern Region';
    }

    res.json({
      success: true,
      city,
      state,
      country,
      formatted: `${city}, ${state}, ${country}`
    });
  } catch (error) {
    res.status(500).json({ error: error.message });
  }
});

// Get weather data
app.post('/api/weather', async (req, res) => {
  try {
    const { latitude, longitude } = req.body;
    const weatherData = await weatherService.getWeatherData(latitude, longitude);
    res.json(weatherData);
  } catch (error) {
    res.status(500).json({ error: error.message });
  }
});

// Get market prices
app.get('/api/market-prices', async (req, res) => {
  try {
    const { crop } = req.query;
    const prices = await marketService.getMarketPrices(crop);
    res.json(prices);
  } catch (error) {
    res.status(500).json({ error: error.message });
  }
});

// Get crop recommendations
app.post('/api/crop-recommendation', async (req, res) => {
  try {
    const { 
      latitude, 
      longitude, 
      soilPh, 
      soilMoisture, 
      soilNutrients,
      season,
      cropRotationHistory
    } = req.body;
    
    const recommendations = await cropRecommendation.getRecommendations({
      latitude,
      longitude,
      soilPh,
      soilMoisture,
      soilNutrients,
      season,
      cropRotationHistory
    });
    
    res.json(recommendations);
  } catch (error) {
    res.status(500).json({ error: error.message });
  }
});

// Disease detection from image
app.post('/api/detect-disease', upload.single('image'), async (req, res) => {
  try {
    if (!req.file) {
      return res.status(400).json({ error: 'No image file provided' });
    }
    
    const imagePath = req.file.path;
    const { language } = req.body;
    
    // First, use traditional computer vision (sharp) for basic analysis
    const basicResult = await diseaseDetection.detectDisease(imagePath);
    
    // Then, enhance with RAG/AI vision if available
    const ragResult = await ragService.detectDisease(imagePath, language || 'en');
    
    // Clean up uploaded file
    await fs.unlink(imagePath);
    
    res.json({
      success: true,
      detection: basicResult.detection,
      aiAnalysis: ragResult,
      recommendations: basicResult.recommendations
    });
  } catch (error) {
    res.status(500).json({ error: error.message });
  }
});

// Translate text
app.post('/api/translate', async (req, res) => {
  try {
    const { text, targetLang } = req.body;
    const translated = await translationService.translate(text, targetLang);
    res.json({ translated });
  } catch (error) {
    res.status(500).json({ error: error.message });
  }
});

// Middleware for optional auth
const authenticateToken = (req, res, next) => {
  const authHeader = req.headers['authorization'];
  const token = authHeader && authHeader.split(' ')[1];
  if (!token) {
    req.user = null;
    return next();
  }
  jwt.verify(token, JWT_SECRET, (err, user) => {
    if (err) {
      req.user = null;
    } else {
      req.user = user;
    }
    next();
  });
};

// Get chat history
app.get('/api/chat/history', authenticateToken, async (req, res) => {
  try {
    if (!req.user) return res.status(401).json({ error: 'Unauthorized' });
    const chats = await db.all('SELECT * FROM chats WHERE user_id = ? ORDER BY timestamp ASC', [req.user.id]);
    res.json({ success: true, chats });
  } catch (error) {
    res.status(500).json({ error: error.message });
  }
});

// Clear chat history
app.delete('/api/chat/history', authenticateToken, async (req, res) => {
  try {
    if (!req.user) return res.status(401).json({ error: 'Unauthorized' });
    await db.run('DELETE FROM chats WHERE user_id = ?', [req.user.id]);
    res.json({ success: true, message: 'Chat history cleared' });
  } catch (error) {
    res.status(500).json({ error: error.message });
  }
});

// Chat interface
app.post('/api/chat', authenticateToken, async (req, res) => {
  try {
    const { message, language, latitude, longitude } = req.body;
    
    // Save user message if logged in
    if (req.user) {
      await db.run(
        'INSERT INTO chats (user_id, message, sender) VALUES (?, ?, ?)',
        [req.user.id, message, 'user']
      );
    }

    const location = latitude && longitude ? { latitude, longitude } : null;
    const response = await cropRecommendation.chatResponse(message, language, location);
    
    const botText = response.response || response.translated || "I've analyzed your query. Here's what I found...";
    
    // Save bot message if logged in
    if (req.user) {
      await db.run(
        'INSERT INTO chats (user_id, message, sender) VALUES (?, ?, ?)',
        [req.user.id, botText, 'bot']
      );
    }
    
    res.json(response);
  } catch (error) {
    res.status(500).json({ error: error.message });
  }
});

// Get crop rotation history
app.post('/api/crop-rotation', async (req, res) => {
  try {
    const { latitude, longitude } = req.body;
    const rotationData = await soilService.getCropRotationHistory(latitude, longitude);
    res.json(rotationData);
  } catch (error) {
    res.status(500).json({ error: error.message });
  }
});

// Tool Calculators
app.post('/api/cost-calculator', async (req, res) => {
  try {
    const result = await costCalculator.calculateCost(req.body);
    res.json(result);
  } catch (error) {
    res.status(500).json({ error: error.message });
  }
});

app.post('/api/crop-calendar', async (req, res) => {
  try {
    const result = await cropCalendar.getCalendar(req.body);
    res.json(result);
  } catch (error) {
    res.status(500).json({ error: error.message });
  }
});

app.post('/api/crop-comparison', async (req, res) => {
  try {
    const result = await cropComparison.compare(req.body);
    res.json(result);
  } catch (error) {
    res.status(500).json({ error: error.message });
  }
});

app.post('/api/fertilizer-calculator', async (req, res) => {
  try {
    const result = await fertilizerCalculator.calculate(req.body);
    res.json(result);
  } catch (error) {
    res.status(500).json({ error: error.message });
  }
});

// Catch-all route for Single Page Application
app.get('*', (req, res) => {
  res.sendFile(path.join(__dirname, 'client/dist/index.html'), (err) => {
    if (err) {
      res.sendFile(path.join(__dirname, 'public/index.html'));
    }
  });
});

// Start server only when executed directly (local dev), not in Vercel serverless environment
if (require.main === module) {
  app.listen(PORT, () => {
    console.log(`Server running on http://localhost:${PORT}`);
  });
}

// Create uploads directory (use /tmp directory on Vercel)
fs.mkdir(uploadDir, { recursive: true }).catch(console.error);

module.exports = app;

