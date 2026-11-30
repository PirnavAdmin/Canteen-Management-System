import React, { useEffect, useRef } from 'react';
import { BellRing, Clock, X } from 'lucide-react';
import { useStaffOrderNotifications } from '../hooks/useStaffOrderNotifications';
import styles from '../styles/staff.module.css';

/**
 * Floating top-center order alert card scoped strictly to the Canteen Staff portal.
 * Renders via Top Layer manual popover when supported (with fixed overlay fallback)
 * so new Cashier-accepted orders are visible across every Canteen Staff page without
 * interrupting focus or altering existing layouts.
 */
export const StaffOrderNotificationCard = () => {
  const {
    activeNotification,
    secondsLeft,
    isExiting,
    dismissNotification
  } = useStaffOrderNotifications();

  const popoverRef = useRef(null);

  useEffect(() => {
    const el = popoverRef.current;
    if (!el) return undefined;

    if (typeof el.showPopover === 'function' && typeof el.hidePopover === 'function') {
      if (activeNotification) {
        try {
          if (!el.matches(':popover-open')) {
            el.showPopover();
          }
        } catch {
          // Ignore if already open or element detached
        }
      } else {
        try {
          if (el.matches(':popover-open')) {
            el.hidePopover();
          }
        } catch {
          // Ignore if already closed
        }
      }
    }

    return () => {
      try {
        if (typeof el.hidePopover === 'function' && el.matches(':popover-open')) {
          el.hidePopover();
        }
      } catch {
        // Ignore cleanup errors
      }
    };
  }, [activeNotification]);

  return (
    <div role="region" aria-label="New Order Notifications">
      {/* Screen-reader live region without stealing user focus */}
      <div className={styles.srOnly} aria-live="polite" aria-atomic="true">
        {activeNotification
          ? `New Order Received! ${activeNotification.orderName}, Token: ${activeNotification.token}`
          : ''}
      </div>

      <div
        ref={popoverRef}
        popover="manual"
        className={styles.orderNotifPopover}
      >
        {activeNotification && (
          <div
            key={activeNotification.key}
            className={`${styles.orderNotifCard} ${isExiting ? styles.orderNotifExiting : ''}`}
          >
            <div className={styles.orderNotifContent}>
              <div className={styles.orderNotifIcon} aria-hidden="true">
                <BellRing size={20} />
                <span className={styles.orderNotifPulse} />
              </div>

              <div className={styles.orderNotifBody}>
                <div className={styles.orderNotifHeader}>
                  <span className={styles.orderNotifHeading}>New Order Received!</span>
                  <div className={styles.orderNotifActions}>
                    <span className={styles.orderNotifCountdown} aria-label={`${secondsLeft} seconds remaining`}>
                      <Clock size={11} aria-hidden="true" />
                      {secondsLeft}s
                    </span>
                    <button
                      type="button"
                      onClick={dismissNotification}
                      className={styles.orderNotifClose}
                      aria-label="Close order notification"
                    >
                      <X size={14} aria-hidden="true" />
                    </button>
                  </div>
                </div>

                <div className={styles.orderNotifDetails}>
                  <div className={styles.orderNotifName}>{activeNotification.orderName}</div>
                  <span className={styles.orderNotifToken}>
                    Token: {activeNotification.token}
                  </span>
                </div>
              </div>
            </div>

            <div className={styles.orderNotifProgressTrack} aria-hidden="true">
              <div className={styles.orderNotifProgressBar} />
            </div>
          </div>
        )}
      </div>
    </div>
  );
};

export default StaffOrderNotificationCard;
