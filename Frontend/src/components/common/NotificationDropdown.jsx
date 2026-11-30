import React, { useState, useRef, useEffect, useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  Bell,
  CheckCheck,
  Trash2,
  Volume2,
  VolumeX,
  ExternalLink,
  ShoppingBag,
  Package,
  AlertTriangle,
  Info,
  CheckCircle2,
  MessageSquare,
  X,
  Radio
} from 'lucide-react';
import { useNotifications } from '../../app/providers/NotificationProvider';

const formatTimeAgo = (dateStr) => {
  if (!dateStr) return '';
  const date = new Date(dateStr);
  const now = new Date();
  const diffSec = Math.floor((now - date) / 1000);

  if (diffSec < 45) return 'Just now';
  if (diffSec < 90) return '1 min ago';
  const diffMin = Math.floor(diffSec / 60);
  if (diffMin < 60) return `${diffMin}m ago`;
  const diffHrs = Math.floor(diffMin / 60);
  if (diffHrs < 24) return `${diffHrs}h ago`;
  const diffDays = Math.floor(diffHrs / 24);
  return `${diffDays}d ago`;
};

export const NotificationDropdown = ({ align = 'right' }) => {
  const [isOpen, setIsOpen] = useState(false);
  const [activeTab, setActiveTab] = useState('all'); // 'all', 'unread', 'order', 'inventory'
  const dropdownRef = useRef(null);
  const navigate = useNavigate();

  const {
    notifications,
    unreadCount,
    unreadCounts,
    isConnected,
    soundEnabled,
    markAsRead,
    markAllAsRead,
    deleteNotification,
    clearAll,
    toggleSound,
    requestDesktopPermission
  } = useNotifications();

  // Close dropdown when clicking outside
  useEffect(() => {
    const handleClickOutside = (event) => {
      if (dropdownRef.current && !dropdownRef.current.contains(event.target)) {
        setIsOpen(false);
      }
    };
    if (isOpen) {
      document.addEventListener('mousedown', handleClickOutside);
    }
    return () => {
      document.removeEventListener('mousedown', handleClickOutside);
    };
  }, [isOpen]);

  const filteredNotifications = useMemo(() => {
    if (!notifications || !Array.isArray(notifications)) return [];
    if (activeTab === 'unread') {
      return notifications.filter((n) => !n.isRead);
    }
    if (activeTab === 'order') {
      return notifications.filter((n) => n.category === 'Order');
    }
    if (activeTab === 'inventory') {
      return notifications.filter((n) => n.category === 'Inventory');
    }
    return notifications;
  }, [notifications, activeTab]);

  const handleNotificationClick = (notif) => {
    if (!notif.isRead) {
      markAsRead(notif.id);
    }
    if (notif.actionUrl) {
      setIsOpen(false);
      navigate(notif.actionUrl);
    }
  };

  const getNotificationIcon = (notif) => {
    const title = (notif.title || '').toLowerCase();
    const type = notif.type;
    const cat = notif.category;

    if (title.includes('ready') || type === 'Success') {
      return <CheckCircle2 className="w-5 h-5 text-emerald-500" />;
    }
    if (type === 'Danger') {
      return <AlertTriangle className="w-5 h-5 text-rose-500" />;
    }
    if (type === 'Warning') {
      return <AlertTriangle className="w-5 h-5 text-amber-500" />;
    }
    if (cat === 'Inventory') {
      return <Package className="w-5 h-5 text-indigo-500" />;
    }
    if (cat === 'Feedback') {
      return <MessageSquare className="w-5 h-5 text-purple-500" />;
    }
    return <ShoppingBag className="w-5 h-5 text-blue-500" />;
  };

  return (
    <div className="relative inline-block text-left" ref={dropdownRef}>
      {/* Bell Trigger Button */}
      <button
        type="button"
        onClick={() => {
          setIsOpen(!isOpen);
          requestDesktopPermission();
        }}
        className="relative p-2 rounded-xl text-slate-600 hover:text-slate-900 hover:bg-slate-100 dark:text-slate-300 dark:hover:text-white dark:hover:bg-slate-800 transition-all duration-150 focus:outline-none focus:ring-2 focus:ring-primary-500"
        title="Notifications"
        aria-label="Notifications"
      >
        <Bell className="w-5 h-5" />

        {/* Live WebSocket connection indicator dot */}
        <span
          className={`absolute bottom-1 right-1 w-2 h-2 rounded-full border-2 border-white dark:border-slate-900 ${
            isConnected ? 'bg-emerald-500' : 'bg-slate-400'
          }`}
          title={isConnected ? 'SignalR Live Connected' : 'Disconnected'}
        />

        {/* Unread count badge with ping pulse */}
        {unreadCount > 0 && (
          <span className="absolute -top-1 -right-1 flex h-5 min-w-5 items-center justify-center px-1 text-[11px] font-bold text-white bg-rose-500 rounded-full ring-2 ring-white dark:ring-slate-900 animate-in zoom-in-50">
            {unreadCount > 99 ? '99+' : unreadCount}
            <span className="absolute inline-flex h-full w-full rounded-full bg-rose-400 opacity-75 animate-ping -z-10" />
          </span>
        )}
      </button>

      {/* Dropdown Popover */}
      {isOpen && (
        <div
          className={`absolute ${
            align === 'right' ? 'right-0' : 'left-0'
          } mt-2 w-80 sm:w-96 rounded-2xl bg-white dark:bg-slate-900 shadow-2xl ring-1 ring-black/5 dark:ring-white/10 z-50 overflow-hidden border border-slate-100 dark:border-slate-800 animate-in fade-in-0 zoom-in-95 duration-150`}
        >
          {/* Header */}
          <div className="p-4 border-b border-slate-100 dark:border-slate-800 flex items-center justify-between bg-slate-50/70 dark:bg-slate-800/50 backdrop-blur-sm">
            <div className="flex items-center gap-2">
              <span className="font-semibold text-slate-900 dark:text-white text-base">Notifications</span>
              {unreadCount > 0 && (
                <span className="px-2 py-0.5 text-xs font-semibold rounded-full bg-rose-100 text-rose-700 dark:bg-rose-900/40 dark:text-rose-300">
                  {unreadCount} new
                </span>
              )}
            </div>

            <div className="flex items-center gap-1">
              {/* Sound Toggle */}
              <button
                type="button"
                onClick={toggleSound}
                className="p-1.5 rounded-lg text-slate-500 hover:text-slate-800 dark:text-slate-400 dark:hover:text-slate-200 hover:bg-slate-200/50 dark:hover:bg-slate-700/50 transition-colors"
                title={soundEnabled ? 'Mute alert sounds' : 'Unmute alert sounds'}
              >
                {soundEnabled ? (
                  <Volume2 className="w-4 h-4 text-emerald-600 dark:text-emerald-400" />
                ) : (
                  <VolumeX className="w-4 h-4 text-slate-400" />
                )}
              </button>

              {/* Mark all as read */}
              {unreadCount > 0 && (
                <button
                  type="button"
                  onClick={markAllAsRead}
                  className="p-1.5 rounded-lg text-slate-500 hover:text-primary-600 dark:text-slate-400 dark:hover:text-primary-400 hover:bg-slate-200/50 dark:hover:bg-slate-700/50 transition-colors"
                  title="Mark all as read"
                >
                  <CheckCheck className="w-4 h-4" />
                </button>
              )}

              {/* Clear all */}
              {notifications.length > 0 && (
                <button
                  type="button"
                  onClick={clearAll}
                  className="p-1.5 rounded-lg text-slate-500 hover:text-rose-600 dark:text-slate-400 dark:hover:text-rose-400 hover:bg-slate-200/50 dark:hover:bg-slate-700/50 transition-colors"
                  title="Clear all notifications"
                >
                  <Trash2 className="w-4 h-4" />
                </button>
              )}
            </div>
          </div>

          {/* Filter Tabs */}
          <div className="flex items-center px-3 pt-2 border-b border-slate-100 dark:border-slate-800 gap-1 bg-white dark:bg-slate-900 text-xs font-medium">
            <button
              type="button"
              onClick={() => setActiveTab('all')}
              className={`pb-2 px-2.5 border-b-2 transition-all ${
                activeTab === 'all'
                  ? 'border-primary-600 text-primary-600 dark:border-primary-400 dark:text-primary-400 font-semibold'
                  : 'border-transparent text-slate-500 hover:text-slate-800 dark:text-slate-400 dark:hover:text-slate-200'
              }`}
            >
              All ({notifications.length})
            </button>
            <button
              type="button"
              onClick={() => setActiveTab('unread')}
              className={`pb-2 px-2.5 border-b-2 transition-all ${
                activeTab === 'unread'
                  ? 'border-primary-600 text-primary-600 dark:border-primary-400 dark:text-primary-400 font-semibold'
                  : 'border-transparent text-slate-500 hover:text-slate-800 dark:text-slate-400 dark:hover:text-slate-200'
              }`}
            >
              Unread ({unreadCount})
            </button>
            <button
              type="button"
              onClick={() => setActiveTab('order')}
              className={`pb-2 px-2.5 border-b-2 transition-all ${
                activeTab === 'order'
                  ? 'border-primary-600 text-primary-600 dark:border-primary-400 dark:text-primary-400 font-semibold'
                  : 'border-transparent text-slate-500 hover:text-slate-800 dark:text-slate-400 dark:hover:text-slate-200'
              }`}
            >
              Orders
            </button>
            <button
              type="button"
              onClick={() => setActiveTab('inventory')}
              className={`pb-2 px-2.5 border-b-2 transition-all ${
                activeTab === 'inventory'
                  ? 'border-primary-600 text-primary-600 dark:border-primary-400 dark:text-primary-400 font-semibold'
                  : 'border-transparent text-slate-500 hover:text-slate-800 dark:text-slate-400 dark:hover:text-slate-200'
              }`}
            >
              Stock
            </button>
          </div>

          {/* Notifications List */}
          <div className="max-h-[380px] overflow-y-auto divide-y divide-slate-100 dark:divide-slate-800">
            {filteredNotifications.length === 0 ? (
              <div className="py-12 px-4 text-center">
                <Bell className="w-10 h-10 text-slate-300 dark:text-slate-600 mx-auto mb-2 opacity-60" />
                <p className="text-sm font-medium text-slate-700 dark:text-slate-300">No notifications</p>
                <p className="text-xs text-slate-400 dark:text-slate-500 mt-0.5">
                  You are all caught up for now!
                </p>
              </div>
            ) : (
              filteredNotifications.map((notif) => (
                <div
                  key={notif.id}
                  onClick={() => handleNotificationClick(notif)}
                  className={`group relative p-3.5 flex items-start gap-3 transition-colors cursor-pointer hover:bg-slate-50 dark:hover:bg-slate-800/60 ${
                    !notif.isRead
                      ? 'bg-blue-50/40 dark:bg-blue-950/20'
                      : 'bg-white dark:bg-slate-900'
                  }`}
                >
                  {/* Category / Status Icon */}
                  <div className="shrink-0 mt-0.5 p-2 rounded-xl bg-slate-100 dark:bg-slate-800 group-hover:scale-105 transition-transform">
                    {getNotificationIcon(notif)}
                  </div>

                  {/* Text details */}
                  <div className="flex-1 min-w-0 pr-6">
                    <div className="flex items-center gap-1.5">
                      <p
                        className={`text-sm truncate ${
                          !notif.isRead
                            ? 'font-bold text-slate-900 dark:text-white'
                            : 'font-medium text-slate-700 dark:text-slate-300'
                        }`}
                      >
                        {notif.title}
                      </p>
                      {!notif.isRead && (
                        <span className="w-2 h-2 rounded-full bg-blue-600 dark:bg-blue-400 shrink-0" />
                      )}
                    </div>
                    <p className="text-xs text-slate-600 dark:text-slate-400 mt-0.5 line-clamp-2 leading-relaxed">
                      {notif.message}
                    </p>
                    <div className="flex items-center gap-2 mt-1.5 text-[11px] text-slate-400 dark:text-slate-500">
                      <span>{formatTimeAgo(notif.createdAt)}</span>
                      {notif.actionUrl && (
                        <span className="flex items-center gap-0.5 text-primary-600 dark:text-primary-400 font-medium hover:underline">
                          View details <ExternalLink className="w-3 h-3" />
                        </span>
                      )}
                    </div>
                  </div>

                  {/* Delete button */}
                  <button
                    type="button"
                    onClick={(e) => {
                      e.stopPropagation();
                      deleteNotification(notif.id);
                    }}
                    className="absolute top-3.5 right-3 p-1 rounded-md text-slate-400 hover:text-rose-500 hover:bg-slate-200/50 dark:hover:bg-slate-700/50 opacity-0 group-hover:opacity-100 transition-all"
                    title="Delete notification"
                  >
                    <X className="w-3.5 h-3.5" />
                  </button>
                </div>
              ))
            )}
          </div>

          {/* Footer */}
          <div className="px-4 py-2.5 bg-slate-50 dark:bg-slate-800/80 border-t border-slate-100 dark:border-slate-800 flex items-center justify-between text-xs text-slate-500 dark:text-slate-400">
            <div className="flex items-center gap-1.5">
              <Radio
                className={`w-3.5 h-3.5 ${
                  isConnected ? 'text-emerald-500 animate-pulse' : 'text-slate-400'
                }`}
              />
              <span className="text-[11px]">
                {isConnected ? 'Real-time WebSocket active' : 'Connecting WebSocket...'}
              </span>
            </div>
            <span className="text-[11px] text-slate-400">
              Sound: {soundEnabled ? 'ON' : 'OFF'}
            </span>
          </div>
        </div>
      )}
    </div>
  );
};

export default NotificationDropdown;
