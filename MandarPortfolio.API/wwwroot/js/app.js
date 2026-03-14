/* ══════════════════════════════════════════════════════════════
   MANDAR PORTFOLIO — Main Application Logic
   Fetches data from ASP.NET Core Web API (http://localhost:5000)
   and renders Education, Skills, Projects sections dynamically
   ══════════════════════════════════════════════════════════════ */

// ─── API Base URL (your backend) ───
//const API_BASE_URL = 'http://localhost:5000/api';
// Use relative URL in production, localhost in development
const API_BASE_URL = window.location.hostname === 'localhost' || window.location.hostname === '127.0.0.1'
    ? 'http://localhost:5000/api'
    : '/api';

// ─── DOM Ready ───
document.addEventListener('DOMContentLoaded', () => {
    initNavbar();
    initScrollReveal();
    initSmoothNavHighlight();

    // Fetch data from backend API
    loadEducation();
    loadSkills();
    loadProjects();
});

/* ══════════════════════════════════════════════════════════════
   NAVBAR — Shrink on scroll + mobile menu close
   ══════════════════════════════════════════════════════════════ */

function initNavbar() {
    const navbar = document.getElementById('mainNav');

    window.addEventListener('scroll', () => {
        if (window.scrollY > 50) {
            navbar.classList.add('scrolled');
        } else {
            navbar.classList.remove('scrolled');
        }
    });

    // Close mobile menu when a link is clicked
    const navLinks = document.querySelectorAll('.navbar-nav .nav-link');
    const navCollapse = document.getElementById('navMenu');
    navLinks.forEach(link => {
        link.addEventListener('click', () => {
            if (navCollapse.classList.contains('show')) {
                new bootstrap.Collapse(navCollapse).hide();
            }
        });
    });
}

/* ══════════════════════════════════════════════════════════════
   NAV HIGHLIGHT — Active link based on scroll position
   ══════════════════════════════════════════════════════════════ */

function initSmoothNavHighlight() {
    const sections = document.querySelectorAll('section[id]');
    const navLinks = document.querySelectorAll('.navbar-nav .nav-link');

    window.addEventListener('scroll', () => {
        let current = '';
        sections.forEach(section => {
            const sectionTop = section.offsetTop - 120;
            if (window.scrollY >= sectionTop) {
                current = section.getAttribute('id');
            }
        });

        navLinks.forEach(link => {
            link.classList.remove('active');
            if (link.getAttribute('href') === `#${current}`) {
                link.classList.add('active');
            }
        });
    });
}

/* ══════════════════════════════════════════════════════════════
   SCROLL REVEAL — Fade in section headers on scroll
   ══════════════════════════════════════════════════════════════ */

function initScrollReveal() {
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('visible');
            }
        });
    }, { threshold: 0.1 });

    document.querySelectorAll('.section-header').forEach(el => {
        el.classList.add('reveal');
        observer.observe(el);
    });
}

/* ══════════════════════════════════════════════════════════════
   API HELPER — Fetch JSON from backend
   ══════════════════════════════════════════════════════════════ */

async function fetchFromAPI(endpoint) {
    const response = await fetch(`${API_BASE_URL}/${endpoint}`);
    if (!response.ok) {
        throw new Error(`API Error: ${response.status} ${response.statusText}`);
    }
    return await response.json();
}

function showError(containerId, message) {
    const container = document.getElementById(containerId);
    container.innerHTML = `
        <div class="error-state">
            <i class="bi bi-exclamation-triangle-fill"></i>
            <p>${message}</p>
            <p style="font-size: 0.8rem; color: var(--text-secondary); margin-top: 10px;">
                Make sure the backend API is running at <code>${API_BASE_URL}</code><br>
                Open a terminal and run: <code>cd MandarPortfolio.API && dotnet run</code>
            </p>
        </div>
    `;
}

/* ══════════════════════════════════════════════════════════════
   SECTION 2: EDUCATION — Fetch & Render
   ══════════════════════════════════════════════════════════════ */

async function loadEducation() {
    try {
        const data = await fetchFromAPI('Education');
        renderEducation(data);
    } catch (error) {
        console.error('Education API Error:', error);
        showError('educationContainer', 'Unable to load education data from API.');
    }
}

function renderEducation(educations) {
    const container = document.getElementById('educationContainer');

    if (!educations || educations.length === 0) {
        container.innerHTML = '<p class="text-center" style="color:var(--text-secondary)">No education records found.</p>';
        return;
    }

    // Add class for the timeline line
    container.classList.add('has-data');

    container.innerHTML = educations.map(edu => `
        <div class="edu-card">
            <div class="edu-dot"></div>
            <div class="edu-card-inner">
                <h4 class="edu-degree">${edu.degree}</h4>
                <p class="edu-institute">
                    <i class="bi bi-building me-1"></i>${edu.instituteName}
                </p>
                <div class="edu-details">
                    <span class="edu-detail-item">
                        <i class="bi bi-mortarboard"></i> ${edu.university}
                    </span>
                    <span class="edu-detail-item">
                        <i class="bi bi-trophy"></i> ${edu.score}
                    </span>
                    <span class="edu-detail-item">
                        <i class="bi bi-calendar3"></i> ${edu.year}
                    </span>
                </div>
            </div>
        </div>
    `).join('');
}

/* ══════════════════════════════════════════════════════════════
   SECTION 3: SKILLS — Fetch & Render
   ══════════════════════════════════════════════════════════════ */

async function loadSkills() {
    try {
        const data = await fetchFromAPI('Skills');
        renderSkills(data);
        // Start skill bar animation after a short delay
        setTimeout(() => animateSkillBars(), 300);
    } catch (error) {
        console.error('Skills API Error:', error);
        showError('skillsContainer', 'Unable to load skills data from API.');
    }
}

function renderSkills(skills) {
    const container = document.getElementById('skillsContainer');

    if (!skills || skills.length === 0) {
        container.innerHTML = '<p class="text-center" style="color:var(--text-secondary)">No skills data found.</p>';
        return;
    }

    container.innerHTML = skills.map(category => `
        <div class="col-lg-4 col-md-6">
            <div class="skill-card">
                <div class="skill-card-header">
                    <div class="skill-card-icon">
                        <i class="bi ${category.icon}"></i>
                    </div>
                    <h4 class="skill-card-title">${category.category}</h4>
                </div>
                ${category.items.map(item => `
                    <div class="skill-item">
                        <div class="skill-name">
                            ${item.name}
                            <span>${item.proficiency}%</span>
                        </div>
                        <div class="skill-bar">
                            <div class="skill-bar-fill" data-width="${item.proficiency}"></div>
                        </div>
                    </div>
                `).join('')}
            </div>
        </div>
    `).join('');
}

function animateSkillBars() {
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                const bars = entry.target.querySelectorAll('.skill-bar-fill');
                bars.forEach((bar, index) => {
                    setTimeout(() => {
                        bar.style.width = bar.dataset.width + '%';
                    }, index * 80);
                });
                observer.unobserve(entry.target);
            }
        });
    }, { threshold: 0.2 });

    document.querySelectorAll('.skill-card').forEach(card => {
        observer.observe(card);
    });
}

/* ══════════════════════════════════════════════════════════════
   SECTION 4: PROJECTS — Fetch & Render
   ══════════════════════════════════════════════════════════════ */

async function loadProjects() {
    try {
        const data = await fetchFromAPI('Projects');
        renderProjects(data);
    } catch (error) {
        console.error('Projects API Error:', error);
        showError('projectsContainer', 'Unable to load projects data from API.');
    }
}

function renderProjects(projects) {
    const container = document.getElementById('projectsContainer');

    if (!projects || projects.length === 0) {
        container.innerHTML = '<p class="text-center" style="color:var(--text-secondary)">No projects found.</p>';
        return;
    }

    container.innerHTML = projects.map(project => `
        <div class="project-card">
            <div class="project-internship-badge">
                <i class="bi bi-briefcase-fill"></i>
                ${project.internship} @ ${project.company}
                &nbsp;|&nbsp;
                <i class="bi bi-calendar3"></i> ${project.internshipPeriod}
            </div>

            <h3 class="project-title">${project.title}</h3>
            <p class="project-company">
                <i class="bi bi-building"></i> ${project.company}
            </p>

            <p class="project-description">${project.description}</p>

            <div class="project-realtime">
                <div class="project-realtime-label">
                    <i class="bi bi-lightning-fill"></i> Real-Time Use Case
                </div>
                <p>${project.realTimeUse}</p>
            </div>

            <h5 class="project-features-title">
                <i class="bi bi-gear-fill" style="color: var(--nebula-blue);"></i> Key Features
            </h5>
            <ul class="project-features">
                ${project.keyFeatures.map(f => `<li>${f}</li>`).join('')}
            </ul>

            <div class="project-tech-tags">
                ${project.technologies.map(t => `<span class="tech-tag">${t}</span>`).join('')}
            </div>
        </div>
    `).join('');

    // Animate project cards on scroll
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.style.opacity = '1';
                entry.target.style.transform = 'translateY(0)';
                observer.unobserve(entry.target);
            }
        });
    }, { threshold: 0.1 });

    document.querySelectorAll('.project-card').forEach((card, i) => {
        card.style.opacity = '0';
        card.style.transform = 'translateY(30px)';
        card.style.transition = `all 0.6s ease ${i * 0.2}s`;
        observer.observe(card);
    });
}
