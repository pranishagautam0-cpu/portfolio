============================================================ -->
  <style>
    /* ----------------------------------------------------------
       1. CSS VARIABLES (design tokens)
       Change colors here and the whole site updates automatically
    ---------------------------------------------------------- */
    :root {
      --navy:        #0d1b2a;   /* main background */
      --navy2:       #1a2f45;   /* secondary background */
      --accent:      #e8a838;   /* gold highlight */
      --accent2:     #f0c060;   /* lighter gold on hover */
      --white:       #ffffff;
      --muted:       rgba(255,255,255,0.55);
      --card-bg:     rgba(255,255,255,0.05);
      --card-border: rgba(232,168,56,0.2);
    }

    /* ----------------------------------------------------------
       2. RESET & BASE
       Remove default browser spacing; set base font & colors
    ---------------------------------------------------------- */
    *, *::before, *::after {
      box-sizing: border-box;
      margin: 0;
      padding: 0;
    }

    html {
      scroll-behavior: smooth; /* smooth jump when nav links are clicked */
    }

    body {
      font-family: 'DM Sans', sans-serif;
      background: var(--navy);
      color: var(--white);
      overflow-x: hidden; /* prevent horizontal scroll */
      line-height: 1.7;
    }

    /* ----------------------------------------------------------
       3. NAVIGATION BAR
       Fixed at top; glass-blur effect; highlights active links
    ---------------------------------------------------------- */
    nav {
      position: fixed;
      top: 0; left: 0; right: 0;
      z-index: 999; /* always on top */
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding: 1.1rem 3rem;
      background: rgba(13, 27, 42, 0.9);
      backdrop-filter: blur(14px);          /* frosted glass */
      -webkit-backdrop-filter: blur(14px);  /* Safari */
      border-bottom: 1px solid rgba(232,168,56,0.15);
      transition: padding 0.3s;
    }

    /* shrink nav on scroll — handled by JS below */
    nav.scrolled { padding: 0.7rem 3rem; }

    .nav-logo {
      font-family: 'Playfair Display', serif;
      font-size: 1.4rem;
      color: var(--accent);
      letter-spacing: 0.04em;
      text-decoration: none;
    }

    .nav-links {
      display: flex;
      gap: 2rem;
      list-style: none;
    }

    .nav-links a {
      color: var(--muted);
      text-decoration: none;
      font-size: 0.85rem;
      letter-spacing: 0.07em;
      text-transform: uppercase;
      transition: color 0.2s;
    }

    .nav-links a:hover,
    .nav-links a.active { color: var(--accent); }

    /* hamburger (mobile) */
    .hamburger {
      display: none;
      flex-direction: column;
      gap: 5px;
      cursor: pointer;
      background: none;
      border: none;
      padding: 4px;
    }
    .hamburger span {
      display: block;
      width: 24px; height: 2px;
      background: var(--white);
      border-radius: 2px;
      transition: all 0.3s;
    }

    /* ----------------------------------------------------------
       4. HERO SECTION
       Full-viewport opening screen with animated headline
    ---------------------------------------------------------- */
    #hero {
      min-height: 100vh;
      display: flex;
      align-items: center;
      padding: 8rem 3rem 4rem;
      position: relative;
      overflow: hidden;
    }

    /* decorative background layers */
    .hero-bg {
      position: absolute; inset: 0;
      background:
        radial-gradient(ellipse 70% 60% at 15% 50%, rgba(232,168,56,0.09) 0%, transparent 65%),
        radial-gradient(ellipse 50% 70% at 85% 20%, rgba(26,47,69,0.7) 0%, transparent 65%);
      pointer-events: none;
    }

    /* subtle dot grid */
    .hero-grid {
      position: absolute; inset: 0;
      background-image:
        radial-gradient(circle, rgba(255,255,255,0.07) 1px, transparent 1px);
      background-size: 40px 40px;
      pointer-events: none;
    }

    .hero-inner {
      position: relative;
      z-index: 1;
      max-width: 760px;
    }

    /* "Available" pill badge */
    .hero-badge {
      display: inline-flex;
      align-items: center;
      gap: 8px;
      font-size: 0.78rem;
      letter-spacing: 0.14em;
      text-transform: uppercase;
      color: var(--accent);
      padding: 0.4rem 1.1rem;
      border: 1px solid rgba(232,168,56,0.35);
      border-radius: 2rem;
      margin-bottom: 1.6rem;
      /* fade-in animation */
      animation: fadeUp 0.8s ease both;
    }

    /* blinking green dot inside the badge */
    .hero-badge::before {
      content: '';
      display: block;
      width: 7px; height: 7px;
      border-radius: 50%;
      background: var(--accent);
      animation: blink 2s infinite;
    }

    @keyframes blink {
      0%, 100% { opacity: 1; transform: scale(1); }
      50%       { opacity: 0.4; transform: scale(0.7); }
    }

    /* big name heading */
    h1 {
      font-family: 'Playfair Display', serif;
      font-size: clamp(3rem, 8vw, 5.8rem);
      font-weight: 900;
      line-height: 1.04;
      letter-spacing: -0.02em;
      margin-bottom: 1.2rem;
      animation: fadeUp 0.8s 0.15s ease both;
    }

    h1 span { color: var(--accent); }

    .hero-sub {
      font-size: 1.08rem;
      color: var(--muted);
      max-width: 500px;
      margin-bottom: 2.5rem;
      animation: fadeUp 0.8s 0.3s ease both;
    }

    .hero-cta {
      display: flex;
      gap: 1rem;
      flex-wrap: wrap;
      animation: fadeUp 0.8s 0.45s ease both;
    }

    /* reusable button styles */
    .btn {
      padding: 0.85rem 2.2rem;
      border-radius: 0.45rem;
      font-size: 0.9rem;
      font-weight: 500;
      letter-spacing: 0.04em;
      text-decoration: none;
      cursor: pointer;
      border: none;
      transition: transform 0.2s, background 0.2s, border-color 0.2s, color 0.2s;
      display: inline-block;
    }

    .btn:hover { transform: translateY(-3px); }

    .btn-gold {
      background: var(--accent);
      color: var(--navy);
    }
    .btn-gold:hover { background: var(--accent2); }

    .btn-ghost {
      background: transparent;
      color: var(--white);
      border: 1px solid rgba(255,255,255,0.25);
    }
    .btn-ghost:hover { border-color: var(--accent); color: var(--accent); }

    /* scroll-down hint */
    .scroll-hint {
      position: absolute;
      bottom: 2.5rem;
      left: 50%;
      transform: translateX(-50%);
      display: flex;
      flex-direction: column;
      align-items: center;
      gap: 6px;
      color: rgba(255,255,255,0.25);
      font-size: 0.7rem;
      letter-spacing: 0.12em;
      text-transform: uppercase;
    }

    .scroll-hint .line {
      width: 1px;
      height: 44px;
      background: linear-gradient(to bottom, var(--accent), transparent);
      animation: scrollLine 1.8s ease-in-out infinite;
    }

    @keyframes scrollLine {
      0%   { transform: scaleY(0); transform-origin: top; }
      49%  { transform: scaleY(1); transform-origin: top; }
      50%  { transform: scaleY(1); transform-origin: bottom; }
      100% { transform: scaleY(0); transform-origin: bottom; }
    }

    /* ----------------------------------------------------------
       5. SECTION WRAPPER — shared layout for all sections
    ---------------------------------------------------------- */
    .section-wrap {
      max-width: 1100px;
      margin: 0 auto;
      padding: 6rem 3rem;
    }

    /* alternate sections get a subtle tinted background */
    .section-tint { background: rgba(255,255,255,0.02); }

    .section-label {
      font-size: 0.74rem;
      letter-spacing: 0.2em;
      text-transform: uppercase;
      color: var(--accent);
      margin-bottom: 0.5rem;
    }

    .section-title {
      font-family: 'Playfair Display', serif;
      font-size: clamp(1.8rem, 4vw, 2.8rem);
      font-weight: 700;
      margin-bottom: 0.6rem;
    }

    .section-rule {
      width: 48px;
      height: 2px;
      background: var(--accent);
      margin-bottom: 3rem;
    }

    /* ----------------------------------------------------------
       6. ABOUT SECTION
       Two-column: avatar left, text right
    ---------------------------------------------------------- */
    .about-grid {
      display: grid;
      grid-template-columns: 280px 1fr;
      gap: 4rem;
      align-items: center;
    }

    .avatar-frame {
      position: relative;
    }

    /* decorative corner lines */
    .avatar-frame::before {
      content: '';
      position: absolute;
      top: -16px; left: -16px;
      width: 60px; height: 60px;
      border-top: 3px solid var(--accent);
      border-left: 3px solid var(--accent);
    }
    .avatar-frame::after {
      content: '';
      position: absolute;
      bottom: -16px; right: -16px;
      width: 60px; height: 60px;
      border-bottom: 3px solid var(--accent);
      border-right: 3px solid var(--accent);
    }

    .avatar-box {
      width: 100%;
      aspect-ratio: 3/4;
      border-radius: 1rem;
      background: var(--navy2);
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      gap: 1rem;
      border: 1px solid var(--card-border);
      /* 
        TO ADD YOUR PHOTO: replace this div with:
        <img src="your-photo.jpg" alt="Pranisha Gautam"
             style="width:100%;aspect-ratio:3/4;object-fit:cover;border-radius:1rem;">
      */
    }

    .avatar-initials {
      width: 90px; height: 90px;
      border-radius: 50%;
      background: linear-gradient(135deg, var(--accent), rgba(232,168,56,0.25));
      display: flex;
      align-items: center;
      justify-content: center;
      font-family: 'Playfair Display', serif;
      font-size: 2.2rem;
      font-weight: 700;
      color: var(--navy);
    }

    .avatar-name {
      font-size: 0.82rem;
      color: var(--muted);
      letter-spacing: 0.06em;
    }

    .about-text p {
      color: rgba(255,255,255,0.72);
      font-size: 0.97rem;
      margin-bottom: 1.1rem;
    }

    .about-text strong { color: var(--accent); font-weight: 500; }

    /* skill chips under the bio */
    .chips {
      display: flex;
      flex-wrap: wrap;
      gap: 0.55rem;
      margin-top: 1.5rem;
    }

    .chip {
      padding: 0.3rem 0.9rem;
      border: 1px solid rgba(232,168,56,0.3);
      border-radius: 2rem;
      font-size: 0.8rem;
      color: var(--accent);
    }

    /* ----------------------------------------------------------
       7. SKILLS SECTION
       Card grid — each card holds one skill category
    ---------------------------------------------------------- */
    .skills-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
      gap: 1.4rem;
    }

    .skill-card {
      background: var(--card-bg);
      border: 1px solid var(--card-border);
      border-radius: 1rem;
      padding: 1.6rem 1.4rem;
      transition: transform 0.25s, border-color 0.25s, box-shadow 0.25s;
    }

    .skill-card:hover {
      transform: translateY(-6px);
      border-color: rgba(232,168,56,0.5);
      box-shadow: 0 16px 40px rgba(0,0,0,0.3);
    }

    .skill-icon { font-size: 1.6rem; margin-bottom: 0.9rem; }

    .skill-category {
      font-size: 0.73rem;
      letter-spacing: 0.13em;
      text-transform: uppercase;
      color: var(--accent);
      margin-bottom: 0.8rem;
    }

    .skill-tags {
      display: flex;
      flex-wrap: wrap;
      gap: 0.4rem;
    }

    .skill-tag {
      padding: 0.22rem 0.65rem;
      background: rgba(255,255,255,0.06);
      border-radius: 0.3rem;
      font-size: 0.78rem;
      color: rgba(255,255,255,0.8);
    }

    /* ----------------------------------------------------------
       8. EDUCATION — vertical timeline
    ---------------------------------------------------------- */
    .timeline {
      position: relative;
      padding-left: 2.2rem;
    }

    /* vertical line */
    .timeline::before {
      content: '';
      position: absolute;
      left: 0; top: 10px; bottom: 10px;
      width: 1px;
      background: linear-gradient(to bottom, var(--accent), rgba(232,168,56,0.08));
    }

    .tl-item {
      position: relative;
      margin-bottom: 2.8rem;
    }

    /* gold dot on timeline */
    .tl-item::before {
      content: '';
      position: absolute;
      left: -2.55rem;
      top: 7px;
      width: 11px; height: 11px;
      border-radius: 50%;
      background: var(--accent);
      box-shadow: 0 0 14px rgba(232,168,56,0.5);
    }

    .tl-degree {
      font-family: 'Playfair Display', serif;
      font-size: 1.15rem;
      font-weight: 700;
      color: var(--accent);
      margin-bottom: 0.25rem;
    }

    .tl-school {
      font-size: 0.9rem;
      color: rgba(255,255,255,0.65);
      margin-bottom: 0.3rem;
    }

    .tl-year {
      font-size: 0.76rem;
      letter-spacing: 0.1em;
      text-transform: uppercase;
      color: rgba(255,255,255,0.3);
    }

    /* ----------------------------------------------------------
       9. PROJECTS
    ---------------------------------------------------------- */
    .projects-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
      gap: 1.8rem;
    }

    .project-card {
      position: relative;
      background: var(--card-bg);
      border: 1px solid var(--card-border);
      border-radius: 1.2rem;
      padding: 2rem;
      overflow: hidden;
      transition: transform 0.3s, border-color 0.3s, box-shadow 0.3s;
    }

    /* gold top stripe */
    .project-card::before {
      content: '';
      position: absolute;
      top: 0; left: 0; right: 0;
      height: 3px;
      background: linear-gradient(90deg, var(--accent), rgba(232,168,56,0.1));
    }

    .project-card:hover {
      transform: translateY(-8px);
      border-color: rgba(232,168,56,0.5);
      box-shadow: 0 20px 50px rgba(0,0,0,0.4);
    }

    /* big ghost number */
    .proj-num {
      position: absolute;
      top: 1rem; right: 1.5rem;
      font-family: 'Playfair Display', serif;
      font-size: 4rem;
      font-weight: 900;
      color: rgba(232,168,56,0.07);
      line-height: 1;
      user-select: none;
    }

    .proj-title {
      font-family: 'Playfair Display', serif;
      font-size: 1.25rem;
      font-weight: 700;
      margin-bottom: 0.7rem;
    }

    .proj-desc {
      font-size: 0.88rem;
      color: var(--muted);
      line-height: 1.75;
      margin-bottom: 1.3rem;
    }

    .proj-techs {
      display: flex;
      flex-wrap: wrap;
      gap: 0.4rem;
      margin-bottom: 1.4rem;
    }

    .tech-badge {
      padding: 0.25rem 0.7rem;
      background: rgba(232,168,56,0.1);
      border: 1px solid rgba(232,168,56,0.2);
      border-radius: 0.3rem;
      font-size: 0.76rem;
      color: var(--accent);
    }

    .proj-link {
      font-size: 0.82rem;
      letter-spacing: 0.06em;
      text-transform: uppercase;
      color: var(--accent);
      text-decoration: none;
      display: inline-flex;
      align-items: center;
      gap: 6px;
      transition: color 0.2s, gap 0.2s;
    }

    .proj-link:hover { color: var(--accent2); gap: 10px; }

    /* ----------------------------------------------------------
       10. ACHIEVEMENTS
    ---------------------------------------------------------- */
    .ach-list {
      display: flex;
      flex-direction: column;
      gap: 1rem;
    }

    .ach-item {
      display: flex;
      align-items: flex-start;
      gap: 1rem;
      padding: 1.3rem 1.6rem;
      background: var(--card-bg);
      border: 1px solid var(--card-border);
      border-radius: 0.9rem;
      transition: border-color 0.2s, transform 0.2s;
    }

    .ach-item:hover {
      border-color: rgba(232,168,56,0.45);
      transform: translateX(6px);
    }

    .ach-dot {
      width: 9px; height: 9px;
      border-radius: 50%;
      background: var(--accent);
      margin-top: 6px;
      flex-shrink: 0;
    }

    .ach-text {
      font-size: 0.94rem;
      color: rgba(255,255,255,0.8);
    }

    /* ----------------------------------------------------------
       11. CONTACT
    ---------------------------------------------------------- */
    #contact { background: linear-gradient(135deg, rgba(232,168,56,0.04) 0%, transparent 60%); }

    .contact-grid {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 4rem;
      align-items: start;
    }

    .contact-item {
      display: flex;
      align-items: flex-start;
      gap: 1.1rem;
      margin-bottom: 1.6rem;
    }

    .contact-icon {
      width: 44px; height: 44px;
      border-radius: 0.6rem;
      background: rgba(232,168,56,0.1);
      border: 1px solid rgba(232,168,56,0.2);
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 1.1rem;
      flex-shrink: 0;
    }

    .contact-label {
      font-size: 0.72rem;
      letter-spacing: 0.1em;
      text-transform: uppercase;
      color: rgba(255,255,255,0.35);
      margin-bottom: 0.2rem;
    }

    .contact-value {
      font-size: 0.95rem;
      color: rgba(255,255,255,0.85);
    }

    .contact-value a {
      color: var(--accent);
      text-decoration: none;
      transition: color 0.2s;
    }
    .contact-value a:hover { color: var(--accent2); }

    .social-row {
      display: flex;
      gap: 1rem;
      margin-top: 2rem;
    }

    .social-btn {
      padding: 0.6rem 1.5rem;
      border: 1px solid rgba(255,255,255,0.15);
      border-radius: 0.4rem;
      color: rgba(255,255,255,0.7);
      text-decoration: none;
      font-size: 0.83rem;
      letter-spacing: 0.05em;
      transition: all 0.2s;
    }
    .social-btn:hover {
      border-color: var(--accent);
      color: var(--accent);
      transform: translateY(-2px);
    }

    /* details card on the right */
    .details-card {
      background: var(--card-bg);
      border: 1px solid var(--card-border);
      border-radius: 1.2rem;
      padding: 2rem;
    }

    .details-card h3 {
      font-family: 'Playfair Display', serif;
      font-size: 1.2rem;
      color: var(--accent);
      margin-bottom: 1.5rem;
    }

    .details-table {
      width: 100%;
      border-collapse: collapse;
      font-size: 0.9rem;
    }

    .details-table td {
      padding: 0.65rem 0;
      border-bottom: 1px solid rgba(255,255,255,0.05);
    }

    .details-table td:first-child { color: rgba(255,255,255,0.38); }
    .details-table td:last-child  { color: rgba(255,255,255,0.82); text-align: right; }

    /* ----------------------------------------------------------
       12. FOOTER
    ---------------------------------------------------------- */
    footer {
      text-align: center;
      padding: 2.5rem 1rem;
      border-top: 1px solid rgba(255,255,255,0.05);
      color: rgba(255,255,255,0.2);
      font-size: 0.8rem;
      letter-spacing: 0.05em;
    }

    footer span { color: var(--accent); }

    /* ----------------------------------------------------------
       13. SCROLL ANIMATIONS
       Elements start invisible and slide up; JS adds .visible
    ---------------------------------------------------------- */
    .fade-in {
      opacity: 0;
      transform: translateY(28px);
      transition: opacity 0.7s ease, transform 0.7s ease;
    }
    .fade-in.visible { opacity: 1; transform: none; }

    /* stagger delays */
    .d1 { transition-delay: 0.1s; }
    .d2 { transition-delay: 0.2s; }
    .d3 { transition-delay: 0.3s; }
    .d4 { transition-delay: 0.4s; }
    .d5 { transition-delay: 0.5s; }
    .d6 { transition-delay: 0.6s; }

    /* shared fade-up keyframe used in hero */
    @keyframes fadeUp {
      from { opacity: 0; transform: translateY(20px); }
      to   { opacity: 1; transform: none; }
    }

    /* ----------------------------------------------------------
       14. RESPONSIVE (mobile)
    ---------------------------------------------------------- */
    @media (max-width: 768px) {
      nav { padding: 1rem 1.5rem; }
      .nav-links { display: none; flex-direction: column; position: absolute; top: 100%; left: 0; right: 0; background: rgba(13,27,42,0.97); padding: 1.5rem 2rem; gap: 1.2rem; }
      .nav-links.open { display: flex; }
      .hamburger { display: flex; }

      #hero { padding: 7rem 1.5rem 4rem; }
      .section-wrap { padding: 4rem 1.5rem; }
      .about-grid  { grid-template-columns: 1fr; gap: 2.5rem; }
      .contact-grid { grid-template-columns: 1fr; gap: 2rem; }
      .avatar-frame::before, .avatar-frame::after { display: none; }
    }