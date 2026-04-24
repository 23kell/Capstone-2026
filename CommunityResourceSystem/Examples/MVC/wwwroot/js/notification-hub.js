// Notification Hub for Real-Time Alerts (SignalR Integration)
// Creator: Yahya Halim
// Created: 03/17/2026
// Summary: JavaScript client for real-time notifications in MVC

class NotificationHub {
    constructor() {
        this.connection = null;
        this.notificationCount = 0;
        this.notificationContainer = null;
        this.isInitialized = false;
    }

    // Initialize the SignalR connection
    async initialize() {
        try {
            // Create SignalR connection
            this.connection = new signalR.HubConnectionBuilder()
                .withUrl("/notificationHub")
                .withAutomaticReconnect()
                .configureLogging(signalR.LogLevel.Information)
                .build();

            // Set up event handlers
            this.setupEventHandlers();

            // Start the connection
            await this.startConnection();
            
            this.isInitialized = true;
            console.log("Notification Hub initialized successfully");
        } catch (error) {
            console.error("Error initializing Notification Hub:", error);
        }
    }

    // Set up SignalR event handlers
    setupEventHandlers() {
        // Handle real-time notifications
        this.connection.on("ReceiveNotification", (notification) => {
            this.handleRealTimeNotification(notification);
        });

        // Handle notification count updates
        this.connection.on("UpdateNotificationCount", (count) => {
            this.updateNotificationCount(count);
        });

        // Handle connection events
        this.connection.onreconnected(() => {
            console.log("Notification Hub reconnected");
            this.refreshNotifications();
        });

        this.connection.onreconnecting(() => {
            console.log("Notification Hub reconnecting...");
        });

        this.connection.onclose(() => {
            console.log("Notification Hub connection closed");
        });
    }

    // Start the SignalR connection
    async startConnection() {
        try {
            await this.connection.start();
            console.log("SignalR connection started");
            
            // Join user group for targeted notifications
            await this.joinUserGroup();
        } catch (error) {
            console.error("Error starting SignalR connection:", error);
            
            // Retry after delay
            setTimeout(() => this.startConnection(), 5000);
        }
    }

    // Join user-specific notification group
    async joinUserGroup() {
        try {
            await this.connection.invoke("JoinUserGroup");
            console.log("Joined user notification group");
        } catch (error) {
            console.error("Error joining user group:", error);
        }
    }

    // Handle incoming real-time notifications
    handleRealTimeNotification(notification) {
        console.log("Received real-time notification:", notification);
        
        // Update notification count
        this.notificationCount++;
        this.updateNotificationCount(this.notificationCount);
        
        // Show notification popup
        this.showNotificationPopup(notification);
        
        // Update notification list if visible
        this.updateNotificationList(notification);
        
        // Play notification sound (optional)
        this.playNotificationSound(notification.priority);
    }

    // Show notification popup in the browser
    showNotificationPopup(notification) {
        // Create notification element
        const notificationElement = this.createNotificationElement(notification);
        
        // Add to notification container
        if (!this.notificationContainer) {
            this.createNotificationContainer();
        }
        
        this.notificationContainer.appendChild(notificationElement);
        
        // Auto-remove after delay
        setTimeout(() => {
            if (notificationElement.parentNode) {
                notificationElement.parentNode.removeChild(notificationElement);
            }
        }, 5000); // 5 seconds
        
        // Show browser notification if permission granted
        this.showBrowserNotification(notification);
    }

    // Create notification container for popups
    createNotificationContainer() {
        this.notificationContainer = document.createElement('div');
        this.notificationContainer.id = 'notification-container';
        this.notificationContainer.style.cssText = `
            position: fixed;
            top: 20px;
            right: 20px;
            z-index: 9999;
            max-width: 400px;
        `;
        document.body.appendChild(this.notificationContainer);
    }

    // Create notification element
    createNotificationElement(notification) {
        const element = document.createElement('div');
        element.className = `alert alert-${this.getAlertClass(notification.priority)} alert-dismissible fade show`;
        element.style.cssText = `
            margin-bottom: 10px;
            box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
            animation: slideInRight 0.3s ease-out;
        `;
        
        element.innerHTML = `
            <div class="d-flex align-items-center">
                <div class="flex-grow-1">
                    <h6 class="mb-1">${notification.title}</h6>
                    <p class="mb-1">${notification.message}</p>
                    <small class="text-muted">${new Date(notification.createdAt).toLocaleString()}</small>
                </div>
                <button type="button" class="close ml-2" data-dismiss="alert" aria-label="Close">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
        `;
        
        // Add click handler for action URL
        if (notification.actionURL) {
            element.style.cursor = 'pointer';
            element.addEventListener('click', () => {
                window.location.href = notification.actionURL;
            });
        }
        
        return element;
    }

    // Get Bootstrap alert class based on priority
    getAlertClass(priority) {
        switch (priority) {
            case 'High':
                return 'danger';
            case 'Medium':
                return 'warning';
            case 'Low':
                return 'info';
            default:
                return 'primary';
        }
    }

    // Show browser notification (if supported and permitted)
    showBrowserNotification(notification) {
        if ('Notification' in window && Notification.permission === 'granted') {
            const browserNotification = new Notification(notification.title, {
                body: notification.message,
                icon: '/images/notification-icon.png',
                tag: notification.notificationId,
                requireInteraction: notification.priority === 'High'
            });
            
            browserNotification.onclick = () => {
                window.focus();
                if (notification.actionURL) {
                    window.location.href = notification.actionURL;
                }
                browserNotification.close();
            };
            
            // Auto-close for non-high priority notifications
            if (notification.priority !== 'High') {
                setTimeout(() => browserNotification.close(), 5000);
            }
        }
    }

    // Update notification count in UI
    updateNotificationCount(count) {
        this.notificationCount = count;
        
        // Update badge elements
        const badges = document.querySelectorAll('.notification-badge');
        badges.forEach(badge => {
            badge.textContent = count;
            badge.style.display = count > 0 ? 'inline-block' : 'none';
        });
        
        // Update tab titles
        const tabs = document.querySelectorAll('[data-notification-tab]');
        tabs.forEach(tab => {
            const originalText = tab.textContent.replace(/\s*\(\d+\)$/, '');
            tab.textContent = count > 0 ? `${originalText} (${count})` : originalText;
        });
    }

    // Update notification list in real-time
    updateNotificationList(notification) {
        // Check if we're on the notification page
        if (window.location.pathname.includes('/Notification')) {
            // Add to unread notifications table
            const unreadTable = document.getElementById('unreadNotificationsTable');
            if (unreadTable) {
                const row = this.createNotificationRow(notification);
                unreadTable.insertBefore(row, unreadTable.firstChild);
            }
            
            // Add to all notifications table
            const allTable = document.getElementById('allNotificationsTable');
            if (allTable) {
                const row = this.createNotificationRow(notification);
                allTable.insertBefore(row, allTable.firstChild);
            }
        }
    }

    // Create table row for notification
    createNotificationRow(notification) {
        const row = document.createElement('tr');
        row.className = 'table-info';
        row.innerHTML = `
            <td>${new Date(notification.createdAt).toLocaleString()}</td>
            <td><span class="badge badge-${this.getAlertClass(notification.priority)}">${notification.type}</span></td>
            <td>${notification.title}</td>
            <td><span class="badge badge-${this.getAlertClass(notification.priority)}">${notification.priority}</span></td>
            <td>
                <button class="btn btn-sm btn-outline-primary" onclick="markAsRead('${notification.notificationId}')">
                    Mark Read
                </button>
            </td>
        `;
        return row;
    }

    // Play notification sound (optional)
    playNotificationSound(priority) {
        if (priority === 'High') {
            // Play sound for high priority notifications
            const audio = new Audio('/sounds/notification-high.mp3');
            audio.play().catch(e => console.log('Could not play notification sound:', e));
        }
    }

    // Refresh notifications from server
    async refreshNotifications() {
        try {
            const response = await fetch('/Notification/GetUnreadNotifications');
            const data = await response.json();
            
            if (data.success) {
                this.updateNotificationCount(data.count);
            }
        } catch (error) {
            console.error('Error refreshing notifications:', error);
        }
    }

    // Request browser notification permission
    async requestNotificationPermission() {
        if ('Notification' in window && Notification.permission === 'default') {
            try {
                const permission = await Notification.requestPermission();
                console.log('Notification permission:', permission);
                return permission === 'granted';
            } catch (error) {
                console.error('Error requesting notification permission:', error);
                return false;
            }
        }
        return Notification.permission === 'granted';
    }

    // Disconnect from hub
    disconnect() {
        if (this.connection) {
            this.connection.stop();
            console.log("Notification Hub disconnected");
        }
    }
}

// Global notification hub instance
window.notificationHub = new NotificationHub();

// Initialize when page loads
document.addEventListener('DOMContentLoaded', async () => {
    // Request notification permission
    await window.notificationHub.requestNotificationPermission();
    
    // Initialize the hub
    await window.notificationHub.initialize();
});

// Clean up when page unloads
window.addEventListener('beforeunload', () => {
    window.notificationHub.disconnect();
});

// Add CSS animation for slide-in effect
const style = document.createElement('style');
style.textContent = `
    @keyframes slideInRight {
        from {
            transform: translateX(100%);
            opacity: 0;
        }
        to {
            transform: translateX(0);
            opacity: 1;
        }
    }
`;
document.head.appendChild(style);
