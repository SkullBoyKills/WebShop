// Admin Dashboard Interactive JavaScript
document.addEventListener('DOMContentLoaded', function() {
    
    // Initialize dashboard animations
    initDashboardAnimations();
    
    // Setup real-time clock
    updateClock();
    setInterval(updateClock, 1000);
    
    // Setup notification system
    setupNotifications();
    
    // Initialize tooltips - DISABLED to prevent % numbers
    // initTooltips();
    
    // Setup keyboard shortcuts
    setupKeyboardShortcuts();
    
    // Setup auto-refresh (optional)
    // setupAutoRefresh();
});

// Dashboard Animations
function initDashboardAnimations() {
    // Staggered animation for cards
    const cards = document.querySelectorAll('.stat-card, .chart-card, .quick-actions, .company-info');
    cards.forEach((card, index) => {
        card.style.opacity = '0';
        card.style.transform = 'translateY(30px)';
        
        setTimeout(() => {
            card.style.transition = 'all 0.6s ease';
            card.style.opacity = '1';
            card.style.transform = 'translateY(0)';
        }, index * 100);
    });
    
    // Animate progress bars
    setTimeout(() => {
        const progressBars = document.querySelectorAll('.progress-bar-modern, .revenue-progress');
        progressBars.forEach(bar => {
            const width = bar.style.width;
            bar.style.width = '0%';
            setTimeout(() => {
                bar.style.transition = 'width 2s ease-in-out';
                bar.style.width = width;
            }, 500);
        });
    }, 1000);
    
    // Animate numbers
    animateNumbers();
}

// Animate counting numbers
function animateNumbers() {
    const numbers = document.querySelectorAll('.stat-number');
    numbers.forEach(number => {
        const target = parseInt(number.textContent);
        let current = 0;
        const increment = target / 50;
        const timer = setInterval(() => {
            current += increment;
            if (current >= target) {
                current = target;
                clearInterval(timer);
            }
            number.textContent = Math.floor(current);
        }, 30);
    });
}

// Real-time clock
function updateClock() {
    const now = new Date();
    const timeString = now.toLocaleTimeString('vi-VN');
    const dateString = now.toLocaleDateString('vi-VN', {
        weekday: 'long',
        year: 'numeric',
        month: 'long',
        day: 'numeric'
    });
    
    // Update if clock elements exist
    const timeElement = document.querySelector('.current-time');
    const dateElement = document.querySelector('.current-date');
    
    if (timeElement) timeElement.textContent = timeString;
    if (dateElement) textContent = dateString;
}

// Notification system
function setupNotifications() {
    // Check for pending orders
    const pendingOrders = parseInt(document.querySelector('.stat-card.warning .stat-number')?.textContent || '0');
    
    if (pendingOrders > 0) {
        showNotification(`Bạn có ${pendingOrders} đơn hàng chưa được duyệt`, 'warning', 5000);
    }
    
    // Check for low stock (example)
    // showNotification('Một số sản phẩm sắp hết hàng', 'info', 3000);
}

function showNotification(message, type = 'info', duration = 3000) {
    const notification = document.createElement('div');
    notification.className = `notification notification-${type}`;
    notification.innerHTML = `
        <div class="notification-content">
            <i class="fas fa-${getNotificationIcon(type)}"></i>
            <span>${message}</span>
            <button class="notification-close">&times;</button>
        </div>
    `;
    
    notification.style.cssText = `
        position: fixed;
        top: 20px;
        right: 20px;
        background: white;
        border-left: 4px solid ${getNotificationColor(type)};
        padding: 15px 20px;
        border-radius: 8px;
        box-shadow: 0 4px 12px rgba(0,0,0,0.15);
        z-index: 9999;
        min-width: 300px;
        transform: translateX(100%);
        transition: transform 0.3s ease;
    `;
    
    document.body.appendChild(notification);
    
    // Slide in
    setTimeout(() => {
        notification.style.transform = 'translateX(0)';
    }, 100);
    
    // Auto remove
    setTimeout(() => {
        removeNotification(notification);
    }, duration);
    
    // Close button
    notification.querySelector('.notification-close').addEventListener('click', () => {
        removeNotification(notification);
    });
}

function removeNotification(notification) {
    notification.style.transform = 'translateX(100%)';
    setTimeout(() => {
        if (notification.parentNode) {
            notification.parentNode.removeChild(notification);
        }
    }, 300);
}

function getNotificationIcon(type) {
    const icons = {
        info: 'info-circle',
        success: 'check-circle',
        warning: 'exclamation-triangle',
        error: 'times-circle'
    };
    return icons[type] || 'info-circle';
}

function getNotificationColor(type) {
    const colors = {
        info: '#3b82f6',
        success: '#10b981',
        warning: '#f59e0b',
        error: '#ef4444'
    };
    return colors[type] || '#3b82f6';
}

// Initialize tooltips
function initTooltips() {
    // Simple tooltip implementation
    const elements = document.querySelectorAll('[title]');
    elements.forEach(element => {
        element.addEventListener('mouseenter', showTooltip);
        element.addEventListener('mouseleave', hideTooltip);
    });
}

function showTooltip(e) {
    const tooltip = document.createElement('div');
    tooltip.className = 'custom-tooltip';
    tooltip.textContent = e.target.getAttribute('title');
    tooltip.style.cssText = `
        position: absolute;
        background: #333;
        color: white;
        padding: 8px 12px;
        border-radius: 6px;
        font-size: 14px;
        z-index: 10000;
        pointer-events: none;
        opacity: 0;
        transition: opacity 0.3s ease;
    `;
    
    document.body.appendChild(tooltip);
    
    const rect = e.target.getBoundingClientRect();
    tooltip.style.left = rect.left + (rect.width / 2) - (tooltip.offsetWidth / 2) + 'px';
    tooltip.style.top = rect.top - tooltip.offsetHeight - 8 + 'px';
    
    setTimeout(() => {
        tooltip.style.opacity = '1';
    }, 100);
    
    e.target._tooltip = tooltip;
    e.target.removeAttribute('title');
    e.target.setAttribute('data-original-title', e.target.getAttribute('title') || tooltip.textContent);
}

function hideTooltip(e) {
    if (e.target._tooltip) {
        e.target._tooltip.remove();
        e.target._tooltip = null;
        e.target.setAttribute('title', e.target.getAttribute('data-original-title') || '');
    }
}

// Keyboard shortcuts
function setupKeyboardShortcuts() {
    document.addEventListener('keydown', function(e) {
        // Ctrl/Cmd + D: Dashboard
        if ((e.ctrlKey || e.metaKey) && e.key === 'd') {
            e.preventDefault();
            window.location.href = '/Admin/HomeAdmin';
        }
        
        // Ctrl/Cmd + P: Products
        if ((e.ctrlKey || e.metaKey) && e.key === 'p') {
            e.preventDefault();
            window.location.href = '/Admin/AdminProducts';
        }
        
        // Ctrl/Cmd + O: Orders
        if ((e.ctrlKey || e.metaKey) && e.key === 'o') {
            e.preventDefault();
            window.location.href = '/Admin/AdminOrders';
        }
        
        // ESC: Close any open modals or notifications
        if (e.key === 'Escape') {
            const notifications = document.querySelectorAll('.notification');
            notifications.forEach(notification => removeNotification(notification));
        }
    });
}

// Auto refresh functionality
function setupAutoRefresh() {
    setInterval(() => {
        refreshDashboardData();
    }, 30000); // Refresh every 30 seconds
}

function refreshDashboardData() {
    // AJAX call to refresh dashboard data
    fetch('/Admin/HomeAdmin/GetDashboardData')
        .then(response => response.json())
        .then(data => {
            updateDashboardNumbers(data);
            showNotification('Dữ liệu đã được cập nhật', 'success', 2000);
        })
        .catch(error => {
            console.error('Error refreshing data:', error);
        });
}

function updateDashboardNumbers(data) {
    const statNumbers = document.querySelectorAll('.stat-number');
    const newValues = [data.tongdh, data.tongdhchuaduyet, data.tongnguoidung, data.tongsp];
    
    statNumbers.forEach((element, index) => {
        if (newValues[index] !== undefined) {
            animateNumberChange(element, newValues[index]);
        }
    });
}

function animateNumberChange(element, newValue) {
    const currentValue = parseInt(element.textContent);
    const difference = newValue - currentValue;
    
    if (difference !== 0) {
        element.style.color = difference > 0 ? '#10b981' : '#ef4444';
        element.textContent = newValue;
        
        // Flash effect
        element.style.transform = 'scale(1.1)';
        setTimeout(() => {
            element.style.transform = 'scale(1)';
            element.style.color = '';
        }, 500);
    }
}

// Chart interactions
function setupChartInteractions() {
    // Sales chart bars
    const salesBars = document.querySelectorAll('.sales-bar');
    salesBars.forEach(bar => {
        bar.addEventListener('click', function() {
            const category = this.getAttribute('data-label');
            showNotification(`Xem chi tiết về ${category}`, 'info');
        });
    });
    
    // Revenue rows
    const revenueRows = document.querySelectorAll('.revenue-row');
    revenueRows.forEach(row => {
        row.addEventListener('click', function() {
            this.style.background = '#f8f9fa';
            setTimeout(() => {
                this.style.background = '';
            }, 200);
        });
    });
}

// Theme switcher (if needed)
function setupThemeSwitcher() {
    const themeToggle = document.querySelector('.theme-toggle');
    if (themeToggle) {
        themeToggle.addEventListener('click', function() {
            document.body.classList.toggle('dark-theme');
            localStorage.setItem('adminTheme', document.body.classList.contains('dark-theme') ? 'dark' : 'light');
        });
        
        // Load saved theme
        const savedTheme = localStorage.getItem('adminTheme');
        if (savedTheme === 'dark') {
            document.body.classList.add('dark-theme');
        }
    }
}

// Export data functionality
function exportDashboardData() {
    const data = {
        timestamp: new Date().toISOString(),
        stats: {
            totalOrders: document.querySelector('.stat-card.primary .stat-number').textContent,
            pendingOrders: document.querySelector('.stat-card.warning .stat-number').textContent,
            totalCustomers: document.querySelector('.stat-card.success .stat-number').textContent,
            totalProducts: document.querySelector('.stat-card.danger .stat-number').textContent
        }
    };
    
    const blob = new Blob([JSON.stringify(data, null, 2)], { type: 'application/json' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `dashboard-export-${new Date().toISOString().split('T')[0]}.json`;
    a.click();
    URL.revokeObjectURL(url);
    
    showNotification('Dữ liệu đã được xuất thành công', 'success');
}

// Performance monitoring
function monitorPerformance() {
    // Monitor page load time
    window.addEventListener('load', function() {
        const loadTime = performance.timing.loadEventEnd - performance.timing.navigationStart;
        console.log(`Dashboard loaded in ${loadTime}ms`);
        
        if (loadTime > 3000) {
            showNotification('Trang tải chậm hơn bình thường', 'warning');
        }
    });
    
    // Monitor memory usage (if supported)
    if (performance.memory) {
        setInterval(() => {
            const memoryUsage = performance.memory.usedJSHeapSize / 1048576; // MB
            if (memoryUsage > 50) {
                console.warn(`High memory usage: ${memoryUsage.toFixed(2)}MB`);
            }
        }, 60000);
    }
}

// Initialize all functionality
monitorPerformance();
setupChartInteractions();

// Utility functions
function formatNumber(num) {
    return new Intl.NumberFormat('vi-VN').format(num);
}

function formatCurrency(amount) {
    return new Intl.NumberFormat('vi-VN', {
        style: 'currency',
        currency: 'VND'
    }).format(amount);
}

function debounce(func, wait) {
    let timeout;
    return function executedFunction(...args) {
        const later = () => {
            clearTimeout(timeout);
            func(...args);
        };
        clearTimeout(timeout);
        timeout = setTimeout(later, wait);
    };
}
