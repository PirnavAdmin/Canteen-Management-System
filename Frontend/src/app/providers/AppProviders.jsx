import React from 'react';
import { ThemeProvider } from './ThemeProvider';
import { AuthProvider } from './AuthProvider';
import { ToastProvider } from './ToastProvider';
import { CanteenProvider } from './CanteenProvider';
import { CategoryProvider } from './CategoryProvider';
import { NotificationProvider } from './NotificationProvider';
import { ToastContainer } from '../../components/common/Toast';

export const AppProviders = ({ children }) => {
  return (
    <ThemeProvider>
      <AuthProvider>
        <NotificationProvider>
          <ToastProvider>
            <CanteenProvider>
              <CategoryProvider>
                {children}
                <ToastContainer />
              </CategoryProvider>
            </CanteenProvider>
          </ToastProvider>
        </NotificationProvider>
      </AuthProvider>
    </ThemeProvider>
  );
};

export default AppProviders;
