import sys
import os
from pptx import Presentation
from pptx.util import Inches, Pt
from pptx.dml.color import RGBColor
from pptx.enum.text import PP_ALIGN, MSO_ANCHOR
from pptx.enum.shapes import MSO_SHAPE

def build_presentation():
    prs = Presentation()
    
    # Set slide dimensions to 16:9 widescreen
    prs.slide_width = Inches(13.333)
    prs.slide_height = Inches(7.5)
    
    blank_slide_layout = prs.slide_layouts[6]
    
    # Color Palette from DESIGN.md
    COLOR_BG = RGBColor(16, 20, 19)        # #101413 Peat Dark
    COLOR_CARD = RGBColor(21, 26, 23)      # #151A17 Peat Surface Card
    COLOR_PRIMARY = RGBColor(192, 255, 0)   # #C0FF00 Chartreuse Foliage Green
    COLOR_TEXT = RGBColor(229, 231, 235)   # #E5E7EB Light Gray Text
    COLOR_MUTED = RGBColor(156, 163, 175)  # #9CA3AF Muted Gray Text
    COLOR_ACCENT = RGBColor(180, 58, 36)    # #B43A24 Earthy Rust
    COLOR_CARD_BORDER = RGBColor(40, 48, 43)

    def set_background(slide):
        background = slide.background
        fill = background.fill
        fill.solid()
        fill.fore_color.rgb = COLOR_BG

    def add_header(slide, title_text, category_text="AI-DRIVEN CROP RECOMMENDATION SYSTEM"):
        # Header category tracker
        tx_box = slide.shapes.add_textbox(Inches(0.8), Inches(0.4), Inches(11.7), Inches(0.4))
        tf = tx_box.text_frame
        tf.word_wrap = True
        p = tf.paragraphs[0]
        p.text = category_text.upper()
        p.font.size = Pt(10)
        p.font.bold = True
        p.font.color.rgb = COLOR_PRIMARY
        p.font.name = "Arial"

        # Slide Title
        tx_box2 = slide.shapes.add_textbox(Inches(0.8), Inches(0.7), Inches(11.7), Inches(0.8))
        tf2 = tx_box2.text_frame
        tf2.word_wrap = True
        p2 = tf2.paragraphs[0]
        p2.text = title_text
        p2.font.size = Pt(24)
        p2.font.bold = True
        p2.font.color.rgb = COLOR_TEXT
        p2.font.name = "Arial"

    def add_card(slide, left, top, width, height, title="", items=None, border_color=COLOR_CARD_BORDER, bg_color=COLOR_CARD):
        shape = slide.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, left, top, width, height)
        shape.fill.solid()
        shape.fill.fore_color.rgb = bg_color
        shape.line.color.rgb = border_color
        shape.line.width = Pt(1)

        if title or items:
            tx_box = slide.shapes.add_textbox(left + Inches(0.2), top + Inches(0.2), width - Inches(0.4), height - Inches(0.4))
            tf = tx_box.text_frame
            tf.word_wrap = True
            
            if title:
                p = tf.paragraphs[0]
                p.text = title
                p.font.size = Pt(16)
                p.font.bold = True
                p.font.color.rgb = COLOR_PRIMARY
                p.font.name = "Arial"
                p.space_after = Pt(10)

            if items:
                for i, item in enumerate(items):
                    p = tf.add_paragraph() if (title or i > 0) else tf.paragraphs[0]
                    p.text = "• " + item if not item.startswith("•") else item
                    p.font.size = Pt(13)
                    p.font.color.rgb = COLOR_TEXT
                    p.font.name = "Arial"
                    p.space_after = Pt(6)
        return shape

    # =========================================================================
    # SLIDE 1: Title Slide
    # =========================================================================
    slide1 = prs.slides.add_slide(blank_slide_layout)
    set_background(slide1)

    # Accent decorative box
    add_card(slide1, Inches(1.0), Inches(1.5), Inches(11.333), Inches(4.5), bg_color=COLOR_CARD, border_color=COLOR_PRIMARY)
    
    tx_box = slide1.shapes.add_textbox(Inches(1.5), Inches(1.8), Inches(10.333), Inches(3.8))
    tf = tx_box.text_frame
    tf.word_wrap = True

    p0 = tf.paragraphs[0]
    p0.text = "AGRICULTURAL AI & PRECISION FARMING PLATFORM"
    p0.font.size = Pt(12)
    p0.font.bold = True
    p0.font.color.rgb = COLOR_PRIMARY
    p0.space_after = Pt(14)

    p1 = tf.add_paragraph()
    p1.text = "AI-Driven Crop Recommendation System"
    p1.font.size = Pt(36)
    p1.font.bold = True
    p1.font.color.rgb = COLOR_TEXT
    p1.space_after = Pt(10)

    p2 = tf.add_paragraph()
    p2.text = "Empowering Farmers with RAG AI Advisories, Vision-Based Disease Diagnosis, Soil Analytics & Real-Time Mandi Markets"
    p2.font.size = Pt(16)
    p2.font.color.rgb = COLOR_MUTED
    p2.space_after = Pt(30)

    p3 = tf.add_paragraph()
    p3.text = "Tech Stack: React • Node.js Express • Google Gemini 2.5 Flash • SQLite • Multilingual (EN/HI/PA/MR)"
    p3.font.size = Pt(12)
    p3.font.color.rgb = COLOR_PRIMARY

    # =========================================================================
    # SLIDE 2: Problem Statement & Vision
    # =========================================================================
    slide2 = prs.slides.add_slide(blank_slide_layout)
    set_background(slide2)
    add_header(slide2, "Problem Statement & Solution Vision")

    add_card(slide2, Inches(0.8), Inches(1.6), Inches(5.6), Inches(5.2), 
             title="Agricultural Challenges Faced Today",
             items=[
                 "Unpredictable Soil Health: Soil nutrient imbalances (N-P-K) and pH variations directly degrade crop yield.",
                 "Delayed Pest & Disease Identification: Plant diseases spread fast; manual misdiagnosis leads to crop loss.",
                 "Price Volatility & Market Opacity: Farmers lack real-time Mandi market insights for optimal crop selling.",
                 "Climate & Weather Instability: Unpredictable rain and temperature shifts disrupt traditional crop cycles.",
                 "Language & Tech Barrier: Most agricultural advisories are not accessible in regional Indian languages."
             ], border_color=COLOR_ACCENT)

    add_card(slide2, Inches(6.8), Inches(1.6), Inches(5.7), Inches(5.2), 
             title="The AI Farming Assistant Solution",
             items=[
                 "Data-Driven Recommendation Engine: Scores top crop choices based on NPK, pH, climate, and crop rotation.",
                 "Computer Vision Disease Diagnosis: Instant disease detection with organic & chemical remedy steps.",
                 "Context-Aware RAG Chatbot: Powered by Google Gemini 2.5 Flash & an internal agricultural knowledge base.",
                 "Real-time Mandi & Weather Data: Live weather forecasts and local market price integration.",
                 "Localized Multilingual Experience: Seamless translation across English, Hindi, Punjabi, and Marathi."
             ], border_color=COLOR_PRIMARY)

    # =========================================================================
    # SLIDE 3: Core Platform Features
    # =========================================================================
    slide3 = prs.slides.add_slide(blank_slide_layout)
    set_background(slide3)
    add_header(slide3, "Core Platform Features & Modules")

    add_card(slide3, Inches(0.8), Inches(1.6), Inches(3.6), Inches(2.5), 
             title="🌱 Crop Recommendation",
             items=["Scored evaluation of NPK, pH & moisture", "Yield & profit margin projection", "Sustainability & rotation advice"])

    add_card(slide3, Inches(4.8), Inches(1.6), Inches(3.6), Inches(2.5), 
             title="🔬 Disease Detection",
             items=["Plant leaf image upload analysis", "AI symptom & pathogen detection", "Organic & chemical remedy steps"])

    add_card(slide3, Inches(8.8), Inches(1.6), Inches(3.7), Inches(2.5), 
             title="🤖 RAG AI Chatbot",
             items=["Google Gemini 2.5 Flash API", "Contextual agricultural knowledge base", "Remembers user soil & location context"])

    add_card(slide3, Inches(0.8), Inches(4.4), Inches(3.6), Inches(2.5), 
             title="📊 Mandi & Weather",
             items=["Live commodity market price feeds", "Hyperlocal weather forecasts", "Harvest timing suggestions"])

    add_card(slide3, Inches(4.8), Inches(4.4), Inches(3.6), Inches(2.5), 
             title="⚡ NPK & Cost Calculators",
             items=["Deficit analysis (Urea, DAP, MOP)", "Input cost & profitability comparison", "Custom crop calendar generation"])

    add_card(slide3, Inches(8.8), Inches(4.4), Inches(3.7), Inches(2.5), 
             title="🌐 Multilingual UI",
             items=["English, Hindi (हिन्दी), Punjabi (ਪੰਜਾਬੀ)", "Marathi (मराठी) support", "High outdoor contrast design system"])

    # =========================================================================
    # SLIDE 4: System Architecture & Tech Stack
    # =========================================================================
    slide4 = prs.slides.add_slide(blank_slide_layout)
    set_background(slide4)
    add_header(slide4, "Technical Architecture & Stack")

    add_card(slide4, Inches(0.8), Inches(1.6), Inches(3.6), Inches(5.2), 
             title="Frontend Layer",
             items=[
                 "Framework: React 18 + Vite",
                 "Language: TypeScript",
                 "Styling: Tailwind CSS",
                 "Animation: Framer Motion",
                 "Icons: Lucide React",
                 "Design System: Modern Farm Ledger (High-contrast outdoor UI)"
             ])

    add_card(slide4, Inches(4.8), Inches(1.6), Inches(3.6), Inches(5.2), 
             title="Backend & Services",
             items=[
                 "Runtime: Node.js & Express.js",
                 "Database: SQLite + Async DAO Layer",
                 "Auth: JWT Authentication + bcrypt",
                 "Services: Soil Engine, Disease Detector, Mandi Service, Weather Sync, Cost Calculator",
                 "File Handling: Multer image upload pipeline"
             ])

    add_card(slide4, Inches(8.8), Inches(1.6), Inches(3.7), Inches(5.2), 
             title="AI & Data Layer",
             items=[
                 "LLM: Google Gemini 2.5 Flash API",
                 "RAG Engine: Custom vector/keyword knowledge retrieval",
                 "Vision Pipeline: Automated plant leaf diagnostic analysis",
                 "Localization: Gemini Translation API for EN, HI, PA, MR",
                 "Deployment: Vercel / Cloud Ready"
             ])

    # =========================================================================
    # SLIDE 5: Multi-Parameter Crop Recommendation Engine
    # =========================================================================
    slide5 = prs.slides.add_slide(blank_slide_layout)
    set_background(slide5)
    add_header(slide5, "Precision Crop Recommendation Engine")

    add_card(slide5, Inches(0.8), Inches(1.6), Inches(5.6), Inches(5.2), 
             title="Input Parameters Analyzed",
             items=[
                 "Soil Chemistry: Nitrogen (N), Phosphorus (P), Potassium (K) levels.",
                 "Soil pH & Moisture: Acidity/Alkalinity range (5.0 - 8.5) and moisture content.",
                 "Geographical Location: Latitude, Longitude & seasonal climate inference.",
                 "Crop Rotation History: Previous crop planted to evaluate soil nitrogen depletion.",
                 "Market Economics: Prevailing market prices and seasonal demand forecasting."
             ])

    add_card(slide5, Inches(6.8), Inches(1.6), Inches(5.7), Inches(5.2), 
             title="Algorithmic Output & Insights",
             items=[
                 "Ranked Crop Suitability: Sorted top 5 crops with percentage suitability score.",
                 "Yield & Profit Estimates: Expected yield in quintals/hectare & profit margins.",
                 "Soil Condition Breakdown: Categorized soil state (e.g. Acidic, Low Nitrogen).",
                 "Sustainability Score: Environmental impact and crop rotation recommendation.",
                 "Water & Duration Metrics: Crop lifecycle length and water consumption requirements."
             ], border_color=COLOR_PRIMARY)

    # =========================================================================
    # SLIDE 6: Computer Vision Crop Disease Detection
    # =========================================================================
    slide6 = prs.slides.add_slide(blank_slide_layout)
    set_background(slide6)
    add_header(slide6, "AI Plant Disease Detection Pipeline")

    add_card(slide6, Inches(0.8), Inches(1.6), Inches(3.6), Inches(5.2), 
             title="1. Image Capture & Upload",
             items=[
                 "Farmer uploads photo of infected plant leaf via mobile/web.",
                 "Multer handles file upload with strict 5MB size limit.",
                 "Automatic image preprocessing and stat extraction."
             ])

    add_card(slide6, Inches(4.8), Inches(1.6), Inches(3.6), Inches(5.2), 
             title="2. Diagnostic Vision Engine",
             items=[
                 "Analyzes visual anomaly patterns, chlorosis, and lesions.",
                 "Detects crop species (Rice, Wheat, Tomato, Cotton, Maize).",
                 "Calculates confidence score (e.g., 90% Early Blight)."
             ], border_color=COLOR_PRIMARY)

    add_card(slide6, Inches(8.8), Inches(1.6), Inches(3.7), Inches(5.2), 
             title="3. Actionable Remedy Plan",
             items=[
                 "Detailed Symptoms List: Spots, halos, defoliation indicators.",
                 "Organic Solution: Neem oil spray, biological control (Trichoderma).",
                 "Chemical Treatment: Targeted fungicide/bactericide dosage.",
                 "Preventive Guidelines: Irrigation & field sanitation advice."
             ])

    # =========================================================================
    # SLIDE 7: Grounded RAG Chatbot
    # =========================================================================
    slide7 = prs.slides.add_slide(blank_slide_layout)
    set_background(slide7)
    add_header(slide7, "Grounded RAG Chatbot (Gemini 2.5 Flash)")

    add_card(slide7, Inches(0.8), Inches(1.6), Inches(5.6), Inches(5.2), 
             title="Knowledge Retrieval (RAG)",
             items=[
                 "Domain Knowledge Base: Embedded expert agronomic data on NPK management, pH correction, pest control, and crop protocols.",
                 "Context Injection: Dynamically binds current user's live soil test data, weather report, and Mandi price into prompt context.",
                 "Zero Hallucination Guardrails: Prevents generic responses by prioritizing validated agricultural literature."
             ])

    add_card(slide7, Inches(6.8), Inches(1.6), Inches(5.7), Inches(5.2), 
             title="Conversational Capabilities",
             items=[
                 "Multilingual Advisory: Natural conversational output in English, Hindi, Punjabi, and Marathi.",
                 "Instant Query Resolution: Answers questions like 'How much Urea for wheat?' or 'How to treat leaf rust?'.",
                 "Adaptive Guidance: Adjusts advice according to field location and seasonal weather shifts."
             ], border_color=COLOR_PRIMARY)

    # =========================================================================
    # SLIDE 8: Fertilizer & Cost Calculator
    # =========================================================================
    slide8 = prs.slides.add_slide(blank_slide_layout)
    set_background(slide8)
    add_header(slide8, "Fertilizer & Financial Analytics Engine")

    add_card(slide8, Inches(0.8), Inches(1.6), Inches(5.6), Inches(5.2), 
             title="NPK Deficit & Fertilizer Calculator",
             items=[
                 "Deficit Analysis: Compares measured soil NPK against targeted crop requirements.",
                 "Dosage Calculation: Precise bag quantity for Urea (46% N), DAP (18% N, 46% P), and MOP (60% K).",
                 "Organic Substitution: Recommends vermicompost and green manure options for sustainable farming."
             ])

    add_card(slide8, Inches(6.8), Inches(1.6), Inches(5.7), Inches(5.2), 
             title="Cost & Crop Comparison Module",
             items=[
                 "Input Expense Estimation: Calculates total seed, fertilizer, pesticide, and labor costs.",
                 "Profitability Forecasting: Predicts net profit based on expected yield & live Mandi rates.",
                 "Multi-Crop Comparison: Side-by-side ROI and water requirement comparison between 3 crops."
             ], border_color=COLOR_PRIMARY)

    # =========================================================================
    # SLIDE 9: Design System & UX Philosophy
    # =========================================================================
    slide9 = prs.slides.add_slide(blank_slide_layout)
    set_background(slide9)
    add_header(slide9, "Design System: 'The Modern Farm Ledger'")

    add_card(slide9, Inches(0.8), Inches(1.6), Inches(5.6), Inches(5.2), 
             title="Visual Identity & Contrast",
             items=[
                 "Outdoor Sunlight Readability: High-contrast palette designed for field usage under direct sunlight.",
                 "Color Tokens:",
                 "  • Chartreuse Green (#C0FF00): Highlighting actionable AI insights.",
                 "  • Peat Dark (#101413): Grounded, eye-friendly background.",
                 "  • Earthy Rust (#B43A24): Warning indicators for pest/disease alerts.",
                 "Typography: Manrope (Display/Body) + DM Mono (Tabular/Prices)."
             ])

    add_card(slide9, Inches(6.8), Inches(1.6), Inches(5.7), Inches(5.2), 
             title="Accessibility & Localization",
             items=[
                 "WCAG AA Compliance: Minimum 4.5:1 text contrast across light/dark themes.",
                 "Multilingual Layouts: Flexible text containers handling variable length in Hindi & Punjabi scripts.",
                 "Low Cognitive Load: Structured card grids, guided multi-step wizards, and zero unnecessary decorative clutter."
             ], border_color=COLOR_PRIMARY)

    # =========================================================================
    # SLIDE 10: Impact, Results & Future Roadmap
    # =========================================================================
    slide10 = prs.slides.add_slide(blank_slide_layout)
    set_background(slide10)
    add_header(slide10, "Impact & Future Expansion Roadmap")

    add_card(slide10, Inches(0.8), Inches(1.6), Inches(5.6), Inches(5.2), 
             title="Socio-Economic Impact",
             items=[
                 "Yield Optimization: 15-25% increase in crop yield through precise NPK balancing.",
                 "Cost Reduction: Prevents fertilizer over-application, reducing input costs by 20%.",
                 "Early Disease Control: Halts disease spread within 24-48 hours of image diagnosis.",
                 "Democratizing AI: Brings state-of-the-art Generative AI directly to rural farmers."
             ], border_color=COLOR_PRIMARY)

    add_card(slide10, Inches(6.8), Inches(1.6), Inches(5.7), Inches(5.2), 
             title="Future Roadmap",
             items=[
                 "IoT Soil Sensor Integration: Real-time telemetry sync for continuous moisture & NPK reading.",
                 "Satellite Imagery (NDVI): Field health monitoring using multispectral satellite data.",
                 "Voice Advisory Interface: Multilingual speech-to-speech interaction for illiterate farmers.",
                 "Offline First Mobile App: Edge ML model execution for remote fields without internet."
             ])

    # =========================================================================
    # SLIDE 11: Conclusion & Q&A
    # =========================================================================
    slide11 = prs.slides.add_slide(blank_slide_layout)
    set_background(slide11)

    add_card(slide11, Inches(1.0), Inches(1.5), Inches(11.333), Inches(4.5), bg_color=COLOR_CARD, border_color=COLOR_PRIMARY)

    tx_box = slide11.shapes.add_textbox(Inches(1.5), Inches(2.0), Inches(10.333), Inches(3.5))
    tf = tx_box.text_frame
    tf.word_wrap = True

    p0 = tf.paragraphs[0]
    p0.text = "THANK YOU"
    p0.font.size = Pt(14)
    p0.font.bold = True
    p0.font.color.rgb = COLOR_PRIMARY
    p0.space_after = Pt(10)

    p1 = tf.add_paragraph()
    p1.text = "AI-Driven Crop Recommendation System"
    p1.font.size = Pt(32)
    p1.font.bold = True
    p1.font.color.rgb = COLOR_TEXT
    p1.space_after = Pt(14)

    p2 = tf.add_paragraph()
    p2.text = "Empowering sustainable, high-yield agriculture through precision AI technology."
    p2.font.size = Pt(16)
    p2.font.color.rgb = COLOR_MUTED
    p2.space_after = Pt(24)

    p3 = tf.add_paragraph()
    p3.text = "Questions & Demonstration"
    p3.font.size = Pt(18)
    p3.font.bold = True
    p3.font.color.rgb = COLOR_PRIMARY

    output_filename = "AI_Driven_Crop_Recommendation_System.pptx"
    prs.save(output_filename)
    print(f"Successfully generated PowerPoint presentation: {os.path.abspath(output_filename)}")

if __name__ == "__main__":
    build_presentation()
