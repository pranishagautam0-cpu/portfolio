/* --------------------------------------------------------
       1. MOBILE HAMBURGER MENU
       Clicking the ☰ button toggles the nav-links open/closed
    -------------------------------------------------------- */
    const hamburger = document.getElementById('hamburger');
    const navLinks  = document.getElementById('nav-links');

    hamburger.addEventListener('click', () => {
      navLinks.classList.toggle('open');
    });

    // Close menu when a nav link is clicked
    navLinks.querySelectorAll('a').forEach(link => {
      link.addEventListener('click', () => navLinks.classList.remove('open'));
    });


    /* --------------------------------------------------------
       2. NAV SHRINK ON SCROLL
       Adds a `.scrolled` class to the nav after scrolling 60px
    -------------------------------------------------------- */
    const navbar = document.getElementById('navbar');

    window.addEventListener('scroll', () => {
      navbar.classList.toggle('scrolled', window.scrollY > 60);
    });


    /* --------------------------------------------------------
       3. ACTIVE NAV LINK HIGHLIGHT
       Watches which section is in view using IntersectionObserver,
       then highlights the matching nav link
    -------------------------------------------------------- */
    const sections = document.querySelectorAll('[id]'); // all sections with an id
    const navAs    = document.querySelectorAll('.nav-links a');

    const sectionObserver = new IntersectionObserver(entries => {
      entries.forEach(entry => {
        if (entry.isIntersecting) {
          navAs.forEach(a => {
            a.classList.toggle(
              'active',
              a.getAttribute('href') === '#' + entry.target.id
            );
          });
        }
      });
    }, { threshold: 0.35 }); // 35% of the section must be visible

    sections.forEach(sec => sectionObserver.observe(sec));


    /* --------------------------------------------------------
       4. SCROLL REVEAL ANIMATIONS
       Elements with class .fade-in start invisible (see CSS).
       This observer adds .visible when they enter the viewport,
       triggering the CSS transition that slides them up.
    -------------------------------------------------------- */
    const fadeEls = document.querySelectorAll('.fade-in');

    const fadeObserver = new IntersectionObserver(entries => {
      entries.forEach(entry => {
        if (entry.isIntersecting) {
          entry.target.classList.add('visible');
          fadeObserver.unobserve(entry.target); // animate once only
        }
      });
    }, { threshold: 0.12 });

    fadeEls.forEach(el => fadeObserver.observe(el));