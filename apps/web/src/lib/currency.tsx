import React from 'react';

/**
 * Get a colored currency symbol for display
 */
export const getCurrencySymbolWithColor = (currency: string): React.ReactNode => {
  switch (currency) {
    case 'BTC':
      return <span className="text-yellow-500">₿</span>;
    case 'USD':
      return <span className="text-green-600">$</span>;
    case 'EUR':
      return <span className="text-blue-600">€</span>;
    default:
      return currency;
  }
};

/**
 * Format currency amount with colored symbols
 */
export const formatCurrencyWithColor = (amount: number, currency: string): React.ReactNode => {
  if (currency === 'BTC') {
    return (
      <span>
        <span className="text-yellow-500">₿</span>{amount.toFixed(8)}
      </span>
    );
  }
  
  const formatted = new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency: currency,
  }).format(amount);
  
  if (currency === 'USD') {
    return <span className="text-green-600">{formatted}</span>;
  } else if (currency === 'EUR') {
    return <span className="text-blue-600">{formatted}</span>;
  }
  
  return formatted;
};

/**
 * Format currency amount without color (for plain text usage)
 */
export const formatCurrency = (amount: number, currency: string): string => {
  if (currency === 'BTC') {
    return `₿${amount.toFixed(8)}`;
  }
  return new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency: currency,
  }).format(amount);
};

/**
 * Get currency color class
 */
export const getCurrencyColorClass = (currency: string): string => {
  switch (currency) {
    case 'BTC':
      return 'text-yellow-500';
    case 'USD':
      return 'text-green-600';
    case 'EUR':
      return 'text-blue-600';
    default:
      return '';
  }
};