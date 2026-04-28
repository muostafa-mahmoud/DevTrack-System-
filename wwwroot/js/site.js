// Add futuristic logic for interactions 
document.addEventListener('DOMContentLoaded', () => {

    // 1. Custom button ripple effect
    const buttons = document.querySelectorAll('.btn-primary, .btn-success, .btn-outline-info');
    buttons.forEach(btn => {
        btn.addEventListener('click', function(e) {
            let x = e.clientX - e.target.offsetLeft;
            let y = e.clientY - e.target.offsetTop;
            
            let ripples = document.createElement('span');
            ripples.style.left = x + 'px';
            ripples.style.top = y + 'px';
            ripples.style.position = 'absolute';
            ripples.style.background = 'rgba(255, 255, 255, 0.4)';
            ripples.style.transform = 'translate(-50%, -50%)';
            ripples.style.pointerEvents = 'none';
            ripples.style.borderRadius = '50%';
            ripples.style.animation = 'ripple 1s linear infinite';
            
            this.style.position = 'relative';
            this.style.overflow = 'hidden';
            this.appendChild(ripples);
            
            setTimeout(() => {
                ripples.remove()
            }, 1000);
        });
    });

    // Ripple CSS injected dynamically
    const style = document.createElement('style');
    style.innerHTML = `
        @keyframes ripple {
            0% { width: 0; height: 0; opacity: 0.5; }
            100% { width: 500px; height: 500px; opacity: 0; }
        }
        .form-select option {
            background-color: #1a1c23;
            color: white;
        }
    `;
    document.head.appendChild(style);

    // 2. Form submission smooth logic (disabling submit buttons to prevent double-clicks)
    const forms = document.querySelectorAll('form');
    forms.forEach(form => {
        form.addEventListener('submit', function(e) {
            const submitBtn = this.querySelector('button[type="submit"]');
            if(submitBtn) {
                // Show loading state
                const originalText = submitBtn.innerHTML;
                submitBtn.innerHTML = '<span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>Processing...';
                submitBtn.classList.add('disabled');
                
                // We let the form submit normally after adding UI flair
            }
        });
    });

    // 3. Optional: dynamic cursor glow tracker
    const blob1 = document.styleSheets[0].cssRules[2]; // Target the pseudo elements for blob if possible
    // For a simple implementation, let's just add hover listeners to glass panels
    const panels = document.querySelectorAll('.glass-panel');
    panels.forEach(panel => {
        panel.addEventListener('mousemove', (e) => {
            const rect = panel.getBoundingClientRect();
            const x = e.clientX - rect.left;
            const y = e.clientY - rect.top;
            
            // Set custom property for CSS to use if we want a soft glow following cursor
            panel.style.setProperty('--mouse-x', `${x}px`);
            panel.style.setProperty('--mouse-y', `${y}px`);
        });
    });
});
