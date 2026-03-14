/* ══════════════════════════════════════════════════════════════
   STARFIELD — Animated space background
   Twinkling stars + subtle nebula glow
   ══════════════════════════════════════════════════════════════ */

(function () {
    const canvas = document.getElementById('starfield');
    if (!canvas) return;
    const ctx = canvas.getContext('2d');

    let width, height, stars, nebulae;

    /* ─── Star ─── */
    class Star {
        constructor() {
            this.x = Math.random() * width;
            this.y = Math.random() * height;
            this.size = Math.random() * 2 + 0.3;
            this.opacity = Math.random() * 0.8 + 0.2;
            this.twinkleSpeed = Math.random() * 0.015 + 0.005;
            this.twinkleOffset = Math.random() * Math.PI * 2;

            const roll = Math.random();
            if (roll < 0.7) {
                this.color = '200, 210, 255';       // cool white
            } else if (roll < 0.85) {
                this.color = '0, 212, 255';          // nebula blue
            } else {
                this.color = '168, 130, 255';        // nebula purple
            }
        }

        draw(time) {
            const twinkle = Math.sin(time * this.twinkleSpeed + this.twinkleOffset);
            const alpha = this.opacity * (0.6 + 0.4 * twinkle);

            ctx.beginPath();
            ctx.arc(this.x, this.y, this.size, 0, Math.PI * 2);
            ctx.fillStyle = `rgba(${this.color}, ${alpha})`;
            ctx.fill();

            // Glow halo for larger stars
            if (this.size > 1.3) {
                ctx.beginPath();
                ctx.arc(this.x, this.y, this.size * 3, 0, Math.PI * 2);
                ctx.fillStyle = `rgba(${this.color}, ${alpha * 0.08})`;
                ctx.fill();
            }
        }
    }

    /* ─── Nebula glow ─── */
    class Nebula {
        constructor() {
            this.x = Math.random() * width;
            this.y = Math.random() * height;
            this.radius = Math.random() * 300 + 150;
            this.opacity = Math.random() * 0.03 + 0.01;
            const colors = [
                '0, 100, 180',
                '60, 20, 140',
                '0, 150, 200',
                '100, 40, 180'
            ];
            this.color = colors[Math.floor(Math.random() * colors.length)];
        }

        draw() {
            const gradient = ctx.createRadialGradient(
                this.x, this.y, 0,
                this.x, this.y, this.radius
            );
            gradient.addColorStop(0, `rgba(${this.color}, ${this.opacity})`);
            gradient.addColorStop(1, `rgba(${this.color}, 0)`);
            ctx.fillStyle = gradient;
            ctx.fillRect(
                this.x - this.radius,
                this.y - this.radius,
                this.radius * 2,
                this.radius * 2
            );
        }
    }

    /* ─── Initialize ─── */
    function init() {
        width = canvas.width = window.innerWidth;
        height = canvas.height = window.innerHeight;

        // Scale star count to screen size, cap at 400
        const starCount = Math.min(Math.floor((width * height) / 2500), 400);
        stars = Array.from({ length: starCount }, () => new Star());
        nebulae = Array.from({ length: 5 }, () => new Nebula());
    }

    /* ─── Render loop ─── */
    let animationId;
    function animate(time) {
        ctx.clearRect(0, 0, width, height);

        // Nebulae (background layer)
        nebulae.forEach(n => n.draw());

        // Stars (foreground layer)
        stars.forEach(s => s.draw(time));

        animationId = requestAnimationFrame(animate);
    }

    /* ─── Resize handler (debounced) ─── */
    let resizeTimeout;
    window.addEventListener('resize', () => {
        clearTimeout(resizeTimeout);
        resizeTimeout = setTimeout(() => {
            cancelAnimationFrame(animationId);
            init();
            animate(0);
        }, 200);
    });

    /* ─── Start ─── */
    init();
    animate(0);
})();
