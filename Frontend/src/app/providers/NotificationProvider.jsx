import React, { createContext, useContext, useState, useEffect, useCallback, useRef, useMemo } from 'react';
import { HubConnectionBuilder, LogLevel, HttpTransportType } from '@microsoft/signalr';
import { useAuth } from './AuthProvider';
import { useToast } from './ToastProvider';
import { notificationService } from '../../services/api/notificationService';
import { soundService } from '../../services/soundService';
import { notifyOrderStatusUpdated } from '../../utils/orderSync';

const NotificationContext = createContext(null);

const resolveHubUrl = () => {
  if (typeof window !== 'undefined' && window.location) {
    const host = window.location.hostname;
    if (host === 'localhost' || host === '127.0.0.1' || host === '0.0.0.0' || host === '::1') {
      return '/hubs/notifications';
    }
  }
  const envBase = import.meta.env.VITE_API_BASE_URL;
  if (envBase) {
    const root = envBase.replace(/\/api(\/v\d+)?\/?$/, '').replace(/\/+$/, '');
    return `${root}/hubs/notifications`;
  }
  return '/hubs/notifications';
};

export const NotificationProvider = ({ children }) => {
  const { user, token, isAuthenticated } = useAuth();
  const toast = useToast();
  const toastRef = useRef(toast);
  useEffect(() => {
    toastRef.current = toast;
  }, [toast]);

  const [notifications, setNotifications] = useState([]);
  const [totalCount, setTotalCount] = useState(0);
  const [unreadCounts, setUnreadCounts] = useState({
    totalUnread: 0,
    orderUnread: 0,
    inventoryUnread: 0,
    systemUnread: 0
  });
  const [isConnected, setIsConnected] = useState(false);
  const [loading, setLoading] = useState(false);
  const [soundEnabled, setSoundEnabled] = useState(soundService.isSoundEnabled());

  const hubConnectionRef = useRef(null);

  // Fetch initial notifications list
  const fetchNotifications = useCallback(async (params = { page: 1, pageSize: 20 }) => {
    if (!isAuthenticated) return;
    try {
      setLoading(true);
      const data = await notificationService.getNotifications(params);
      if (data && data.items) {
        setNotifications(data.items);
        setTotalCount(data.totalCount || data.items.length);
      } else if (Array.isArray(data)) {
        setNotifications(data);
        setTotalCount(data.length);
      }
    } catch (err) {
      console.warn('Failed to fetch notifications:', err.message);
    } finally {
      setLoading(false);
    }
  }, [isAuthenticated]);

  // Refresh unread counts
  const fetchUnreadCounts = useCallback(async () => {
    if (!isAuthenticated) return;
    try {
      const counts = await notificationService.getUnreadCounts();
      if (counts) {
        setUnreadCounts(counts);
      }
    } catch (err) {
      console.warn('Failed to fetch unread notification counts:', err.message);
    }
  }, [isAuthenticated]);

  // Mark single notification as read
  const markAsRead = useCallback(async (id) => {
    try {
      await notificationService.markAsRead(id);
      setNotifications((prev) =>
        prev.map((n) => (n.id === id ? { ...n, isRead: true } : n))
      );
      setUnreadCounts((prev) => ({
        ...prev,
        totalUnread: Math.max(0, (prev.totalUnread || 0) - 1)
      }));
    } catch (err) {
      console.error('Failed to mark notification as read:', err);
    }
  }, []);

  // Mark all notifications as read
  const markAllAsRead = useCallback(async () => {
    try {
      await notificationService.markAllAsRead();
      setNotifications((prev) => prev.map((n) => ({ ...n, isRead: true })));
      setUnreadCounts({
        totalUnread: 0,
        orderUnread: 0,
        inventoryUnread: 0,
        systemUnread: 0
      });
      soundService.playSuccessSound();
    } catch (err) {
      console.error('Failed to mark all notifications as read:', err);
    }
  }, []);

  // Delete single notification
  const deleteNotification = useCallback(async (id) => {
    try {
      await notificationService.deleteNotification(id);
      setNotifications((prev) => prev.filter((n) => n.id !== id));
      setTotalCount((prev) => Math.max(0, prev - 1));
      fetchUnreadCounts();
    } catch (err) {
      console.error('Failed to delete notification:', err);
    }
  }, [fetchUnreadCounts]);

  // Clear all notifications
  const clearAll = useCallback(async () => {
    try {
      await notificationService.clearAll();
      setNotifications([]);
      setTotalCount(0);
      setUnreadCounts({
        totalUnread: 0,
        orderUnread: 0,
        inventoryUnread: 0,
        systemUnread: 0
      });
    } catch (err) {
      console.error('Failed to clear notifications:', err);
    }
  }, []);

  // Dynamically join an outlet group in SignalR
  const joinOutletGroup = useCallback(async (outletId) => {
    if (!outletId) return;
    try {
      if (hubConnectionRef.current && hubConnectionRef.current.state === 'Connected') {
        await hubConnectionRef.current.invoke('JoinOutletGroup', Number(outletId));
      }
    } catch (err) {
      console.warn('Failed to invoke JoinOutletGroup:', err);
    }
  }, []);

  // Listen for global outlet changes (e.g. from staff / admin navbar switcher)
  useEffect(() => {
    const handleOutletChanged = (e) => {
      const oid = e?.detail?.outletId;
      if (oid) {
        joinOutletGroup(oid);
      }
    };
    window.addEventListener('cms:outlet_changed', handleOutletChanged);
    return () => window.removeEventListener('cms:outlet_changed', handleOutletChanged);
  }, [joinOutletGroup]);

  // Toggle audio
  const toggleSound = useCallback(() => {
    const nextState = soundService.toggleSound();
    setSoundEnabled(nextState);
    return nextState;
  }, []);

  // Request browser desktop notification permission
  const requestDesktopPermission = useCallback(async () => {
    if (typeof window !== 'undefined' && 'Notification' in window) {
      if (Notification.permission === 'default') {
        await Notification.requestPermission();
      }
    }
  }, []);

  // Setup SignalR connection
  useEffect(() => {
    if (!isAuthenticated) {
      if (hubConnectionRef.current) {
        hubConnectionRef.current.stop();
        hubConnectionRef.current = null;
        setIsConnected(false);
      }
      return;
    }

    // Load initial data
    fetchNotifications();
    fetchUnreadCounts();

    const hubUrl = resolveHubUrl();
    const connection = new HubConnectionBuilder()
      .withUrl(hubUrl, {
        accessTokenFactory: () => {
          return token || localStorage.getItem('token') || localStorage.getItem('auth_token') || '';
        },
        transport: HttpTransportType.WebSockets | HttpTransportType.LongPolling
      })
      .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
      .configureLogging(LogLevel.Warning)
      .build();

    connection.on('ReceiveNotification', (newNotif) => {
      // 1. Add to state
      setNotifications((prev) => [newNotif, ...prev.filter((n) => n.id !== newNotif.id)]);
      setTotalCount((prev) => prev + 1);

      // 2. Increment unread counts
      setUnreadCounts((prev) => ({
        ...prev,
        totalUnread: (prev.totalUnread || 0) + 1,
        orderUnread: newNotif.category === 'Order' ? (prev.orderUnread || 0) + 1 : prev.orderUnread,
        inventoryUnread: newNotif.category === 'Inventory' ? (prev.inventoryUnread || 0) + 1 : prev.inventoryUnread,
        systemUnread: newNotif.category === 'System' || newNotif.category === 'Feedback' ? (prev.systemUnread || 0) + 1 : prev.systemUnread
      }));

      // 3. Display visible on-screen Toast popup
      if (toastRef.current) {
        const notifType = (newNotif.type || '').toLowerCase();
        if (notifType === 'success') {
          toastRef.current.success(newNotif.title, newNotif.message);
        } else if (notifType === 'danger' || notifType === 'error') {
          toastRef.current.error(newNotif.title, newNotif.message);
        } else if (notifType === 'warning') {
          toastRef.current.warning(newNotif.title, newNotif.message);
        } else {
          toastRef.current.info(newNotif.title, newNotif.message);
        }
      }

      // 4. Play appropriate procedural Web Audio chime
      const titleLower = (newNotif.title || '').toLowerCase();
      const msgLower = (newNotif.message || '').toLowerCase();

      if (titleLower.includes('ready') || msgLower.includes('ready')) {
        soundService.playTokenReadySound();
      } else if (titleLower.includes('new order') || titleLower.includes('order #')) {
        soundService.playNewOrderSound();
      } else if (newNotif.type === 'Danger' || newNotif.type === 'Warning') {
        soundService.playAlertSound();
      } else {
        soundService.playSuccessSound();
      }

      // 4. Desktop notification if browser permitted
      if (typeof window !== 'undefined' && 'Notification' in window && Notification.permission === 'granted') {
        try {
          new Notification(newNotif.title, {
            body: newNotif.message,
            icon: '/favicon.ico'
          });
        } catch (_) { }
      }

      // 5. Real-time Order synchronization without polling
      if (newNotif.category === 'Order' || newNotif.entityType === 'Order') {
        let mappedStatus = 'Placed';
        const tLower = (newNotif.title || '').toLowerCase();
        if (tLower.includes('ready')) mappedStatus = 'Ready for Pickup';
        else if (tLower.includes('preparing') || tLower.includes('being prepared')) mappedStatus = 'Preparing';
        else if (tLower.includes('accepted')) mappedStatus = 'Accepted';
        else if (tLower.includes('cancelled')) mappedStatus = 'Cancelled';
        else if (tLower.includes('collected') || tLower.includes('completed')) mappedStatus = 'Collected';

        notifyOrderStatusUpdated({
          id: newNotif.entityId,
          orderId: newNotif.entityId,
          status: mappedStatus,
          newStatus: mappedStatus,
          title: newNotif.title,
          message: newNotif.message
        });
      }
    });

    connection
      .start()
      .then(() => {
        setIsConnected(true);
        hubConnectionRef.current = connection;
      })
      .catch((err) => {
        console.warn('SignalR Hub Connection error:', err.message);
        setIsConnected(false);
      });

    connection.onreconnected(() => {
      setIsConnected(true);
      fetchUnreadCounts();
    });

    connection.onclose(() => {
      setIsConnected(false);
    });

    return () => {
      if (connection) {
        connection.stop();
      }
    };
  }, [isAuthenticated, token, fetchNotifications, fetchUnreadCounts]);

  const unreadCount = useMemo(() => {
    const unreadInList = Array.isArray(notifications) ? notifications.filter((n) => !n.isRead).length : 0;
    return Math.max(unreadCounts.totalUnread || 0, unreadInList);
  }, [notifications, unreadCounts.totalUnread]);

  const value = {
    notifications,
    totalCount,
    unreadCounts,
    unreadCount,
    isConnected,
    loading,
    soundEnabled,
    fetchNotifications,
    fetchUnreadCounts,
    markAsRead,
    markAllAsRead,
    deleteNotification,
    clearAll,
    joinOutletGroup,
    toggleSound,
    requestDesktopPermission
  };

  return (
    <NotificationContext.Provider value={value}>
      {children}
    </NotificationContext.Provider>
  );
};

export const useNotifications = () => {
  const context = useContext(NotificationContext);
  if (!context) {
    throw new Error('useNotifications must be used within a NotificationProvider');
  }
  return context;
};

export default NotificationProvider;
