---
name: Farm AI Design System
description: A clean, high-contrast, organic design system for the AI-powered agricultural advisory platform.
colors:
  primary: "#c0ff00"
  primary-hover: "#b4f000"
  accent-rust: "#b43a24"
  neutral-bg-dark: "#101413"
  neutral-bg-light: "#f6f8f5"
  neutral-card-dark: "#151a17"
  neutral-card-light: "#ffffff"
  text-dark: "#e5e7eb"
  text-light: "#101413"
typography:
  display:
    fontFamily: "Manrope, system-ui, sans-serif"
    fontSize: "clamp(2rem, 5vw, 3.5rem)"
    fontWeight: 700
    lineHeight: 1.1
    letterSpacing: "-0.02em"
  body:
    fontFamily: "Manrope, system-ui, sans-serif"
    fontSize: "1rem"
    fontWeight: 400
    lineHeight: 1.6
  mono:
    fontFamily: "DM Mono, monospace"
    fontSize: "0.875rem"
    fontWeight: 400
  serif:
    fontFamily: "Instrument Serif, Georgia, serif"
    fontSize: "1.1rem"
    fontWeight: 400
rounded:
  sm: "8px"
  md: "16px"
  lg: "24px"
spacing:
  xs: "4px"
  sm: "8px"
  md: "16px"
  lg: "24px"
  xl: "32px"
components:
  button-primary:
    backgroundColor: "{colors.primary}"
    textColor: "#0b0d09"
    rounded: "{rounded.sm}"
    padding: "12px 24px"
  button-primary-hover:
    backgroundColor: "{colors.primary-hover}"
---

# Design System: Farm AI

## 1. Overview

**Creative North Star: "The Modern Farm Ledger"**

Farm AI is an analytical and advisory platform that needs to feel trustworthy, highly readable, and deeply integrated with agricultural context. Instead of generic modern SaaS gradients or dark-themed neon game interfaces, this design system models itself after a clean, organic physical ledger: structured tables, generous white space, clear typography, and colors drawn from soil, crops, and foliage.

This system is built to serve outdoor usage (high-contrast sunlight readability) as well as indoor planning. 

**Key Characteristics:**
- **High Information Density with Breathable Spacing**: Structured grids that make complex soil and cost reports readable.
- **Organic Earthy Colorways**: Grounded neutral tones combined with a single vibrant foliage green and a clay/mustard warning accent.
- **Tactile Details**: Solid, thin borders (1px) and defined, minimal shadow states instead of floating blurry elements.

## 2. Colors

The color palette is split into two modes (Light/Dark) sharing the same primary organic brand color.

### Primary
- **Chartreuse Yellow** (#c0ff00): A vibrant tech-organic yellow-green representing active advisory insights, modern technology, and calls to action.

### Secondary
- **Earthy Rust** (#b43a24): Used for warning states, alerts, pest risks, and disease severity markers.

### Neutral
- **Olive Charcoal (Dark Bg)** (#101413): The deep dark mode base, inspired by wet peat soil.
- **Peat Surface (Dark Card)** (#151a17): Dark mode container backgrounds.
- **Linen White (Light Bg)** (#f6f8f5): The crisp, paper-like light mode base.
- **Cotton Card (Light Card)** (#ffffff): Light mode container backgrounds.

### Named Rules
**The Outdoor Contrast Rule.** Body text must always hit a contrast ratio of at least 5:1. Never use light gray text on a light background or dark gray text on a dark background.
**The Chartreuse Constraint.** Chartreuse is highly active; use it on no more than 10% of any screen. If everything is chartreuse, nothing is important.

## 3. Typography

**Base / Sans-Serif Font:** Manrope (with system fallback)
**Technical / Monospace Font:** DM Mono (with system fallback)
**Stylistic / Serif Font:** Instrument Serif (with Georgia fallback)

### Hierarchy
- **Display** (Bold (700), clamp(2rem, 5vw, 3.5rem), 1.1): Used for main page headers and large dashboard statistics.
- **Headline** (Semi-Bold (600), 1.75rem, 1.2): Used for card headings and section titles (using `Manrope`).
- **Title** (Medium (500), 1.25rem, 1.3): Used for subheadings and list headers (using `Manrope`).
- **Body** (Regular (400), 1rem, 1.6): Used for description copy, chat dialogue, and table content (using `Manrope`).
- **Technical / Tabular** (Medium (500), 1rem, mono): Used for prices, metrics, coordinates, status markers, and lists (using `DM Mono`).
- **Stylistic Details** (Italic, 1.1rem, serif): Used for secondary display texts, guidelines, or footnotes (using `Instrument Serif`).
- **Label** (Semi-Bold (600), 0.875rem, 0.05em, uppercase): Used for small labels, status indicators, and column headers (using `DM Mono`).

### Named Rules
**The Prose Ceiling.** Any paragraphs of body prose must be capped at a maximum width of 70ch to ensure scanning legibility.

## 4. Elevation

Farm AI relies on structural depth rather than floating blur effects.

### Shadow Vocabulary
- **Tactile Rest** (0 1px 3px rgba(0, 0, 0, 0.05)): Used for cards and container components.
- **Tactile Lift** (0 4px 12px rgba(0, 0, 0, 0.1)): Used on hover for interactive elements like cards and buttons.

### Named Rules
**The Hard Edge Rule.** No box-shadow may exceed 16px blur. Shadows are structural indicators of physical elevation, not atmospheric decoration.

## 5. Components

### Buttons
- **Shape:** Rounded-xl (8px radius)
- **Primary:** Foliage Green background with deep olive charcoal text, padding (12px 24px).
- **Hover / Focus:** Foliage Green Hover (#34d399) with scale shift (scale(1.02)).

### Cards / Containers
- **Corner Style:** Rounded-3xl (16px radius)
- **Background:** Peat Surface (#12160f) in dark mode, Cotton Card (#ffffff) in light mode.
- **Border:** 1px solid border (#white/10 in dark, #black/5 in light).
- **Internal Padding:** Generous (24px to 32px depending on screen size).

### Inputs / Fields
- **Style:** Flat 1px border (#white/10 in dark, #black/15 in light) with transparent background.
- **Focus:** Border shifts to Foliage Green with a clean, unblurred focus ring outline.

## 6. Do's and Don'ts

### Do:
- **Do** use a solid 1px border on all containers to ground them against the background.
- **Do** translate all text labels dynamically using the language selector.
- **Do** keep charts high-contrast (using Foliage Green and Earthy Clay as the data fills).

### Don't:
- **Don't** use glassmorphic text-blur filters over complex background images.
- **Don't** use text gradients (`background-clip: text`) for headers.
- **Don't** use neon cyan, purple, or pure black (#000000) for page surfaces.
