import { useState } from 'react';
import { LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, Legend } from 'recharts';
import { useQuery } from '@tanstack/react-query';
import { Card, CardContent, CardHeader, CardTitle } from './ui/card';
import { Button } from './ui/button';
import { API_BASE_URL } from '../lib/api';
import { useTheme } from '../contexts/ThemeContext';
import type { PriceHistoryApiPoint } from '../types/api';

interface ChartData {
  date: string;
  usdPrice: number;
  eurPrice: number;
  formattedDate: string;
}

type TimePeriod = '30' | '90' | '365';
type ViewMode = 'dual' | 'usd' | 'eur';

const TIME_PERIODS = [
  { value: '30' as TimePeriod, label: '30D' },
  { value: '90' as TimePeriod, label: '90D' },
  { value: '365' as TimePeriod, label: '1Y' },
] as const;

const VIEW_MODES = [
  { value: 'dual' as ViewMode, label: 'USD + EUR' },
  { value: 'usd' as ViewMode, label: 'USD Only' },
  { value: 'eur' as ViewMode, label: 'EUR Only' },
] as const;

export function BitcoinPriceChart() {
  const { theme } = useTheme();
  const [selectedPeriod, setSelectedPeriod] = useState<TimePeriod>('30');
  const [viewMode, setViewMode] = useState<ViewMode>('dual');

  // Fetch USD data
  const { data: usdData, isLoading: usdLoading, error: usdError } = useQuery({
    queryKey: ['priceHistory', 'usd', selectedPeriod],
    queryFn: async (): Promise<PriceHistoryApiPoint[]> => {
      const token = localStorage.getItem('auth_token');
      const response = await fetch(`${API_BASE_URL}/api/prices/history?coinId=bitcoin&vsCurrency=usd&days=${selectedPeriod}`, {
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json',
        },
      });
      
      if (!response.ok) {
        throw new Error('Failed to fetch USD price history');
      }
      
      return response.json();
    },
  });

  // Fetch EUR data
  const { data: eurData, isLoading: eurLoading, error: eurError } = useQuery({
    queryKey: ['priceHistory', 'eur', selectedPeriod],
    queryFn: async (): Promise<PriceHistoryApiPoint[]> => {
      const token = localStorage.getItem('auth_token');
      const response = await fetch(`${API_BASE_URL}/api/prices/history?coinId=bitcoin&vsCurrency=eur&days=${selectedPeriod}`, {
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json',
        },
      });
      
      if (!response.ok) {
        throw new Error('Failed to fetch EUR price history');
      }
      
      return response.json();
    },
    enabled: viewMode !== 'usd', // Only fetch EUR data when needed
  });

  const formatChartData = (usdData: PriceHistoryApiPoint[], eurData: PriceHistoryApiPoint[]): ChartData[] => {
    // Since both datasets should have the same number of points but might have different timestamps,
    // we'll merge them by index position instead of exact timestamp matching
    const maxLength = Math.max(usdData.length, eurData.length);
    const result: ChartData[] = [];
    
    for (let i = 0; i < maxLength; i++) {
      const usdPoint = usdData[i];
      const eurPoint = eurData[i];
      
      // Use USD timestamp as primary, EUR timestamp as fallback
      const timestamp = usdPoint?.timestamp || eurPoint?.timestamp;
      const date = new Date(timestamp);
      
      const usdPrice = usdPoint ? Number(usdPoint.price) : 0;
      const eurPrice = eurPoint ? Number(eurPoint.price) : 0;
      
      result.push({
        date: timestamp,
        usdPrice: usdPrice,
        eurPrice: eurPrice,
        formattedDate: date.toLocaleDateString('en-US', { 
          month: 'short', 
          day: 'numeric',
          ...(selectedPeriod === '365' ? { year: 'numeric' } : {})
        }),
      });
    }
    
    return result;
  };

  const isLoading = () => {
    switch (viewMode) {
      case 'usd':
        return usdLoading;
      case 'eur':
        return eurLoading;
      case 'dual':
        return usdLoading || eurLoading;
      default:
        return false;
    }
  };

  const error = usdError || eurError;
  
  // Determine if we have the required data for the current view mode
  const hasRequiredData = () => {
    switch (viewMode) {
      case 'usd':
        return usdData;
      case 'eur':
        return eurData;
      case 'dual':
        return usdData && eurData;
      default:
        return false;
    }
  };

  const chartData = hasRequiredData() 
    ? formatChartData(usdData || [], eurData || []) 
    : [];

  // Debug logging
  console.log('BitcoinPriceChart Debug:', {
    viewMode,
    selectedPeriod,
    usdDataCount: usdData?.length || 0,
    eurDataCount: eurData?.length || 0,
    chartDataCount: chartData.length,
    hasRequiredData: hasRequiredData(),
    isLoading: isLoading(),
    usdError: usdError?.message,
    eurError: eurError?.message,
  });

  // Get current prices for display
  const currentUsdPrice = chartData.length > 0 ? chartData[chartData.length - 1].usdPrice : 0;
  const currentEurPrice = chartData.length > 0 ? chartData[chartData.length - 1].eurPrice : 0;
  
  // Calculate price changes
  const previousUsdPrice = chartData.length > 1 ? chartData[chartData.length - 2].usdPrice : currentUsdPrice;
  const previousEurPrice = chartData.length > 1 ? chartData[chartData.length - 2].eurPrice : currentEurPrice;
  
  const usdChange = currentUsdPrice - previousUsdPrice;
  const eurChange = currentEurPrice - previousEurPrice;
  
  const usdChangePercent = previousUsdPrice > 0 ? ((usdChange / previousUsdPrice) * 100) : 0;
  const eurChangePercent = previousEurPrice > 0 ? ((eurChange / previousEurPrice) * 100) : 0;

  const formatPrice = (price: number, currency: 'USD' | 'EUR') => {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: currency,
      minimumFractionDigits: 0,
      maximumFractionDigits: 0,
    }).format(price);
  };

  const customTooltip = ({ active, payload, label }: any) => {
    if (active && payload && payload.length) {
      return (
        <div className={`border rounded-lg p-3 shadow-lg ${
          theme === 'dark'
            ? 'bg-neutral-800 border-neutral-600 text-white'
            : 'bg-white border-gray-300'
        }`}>
          <p className={`text-sm ${
            theme === 'dark' ? 'text-gray-200' : 'text-gray-600'
          }`}>
            {label}
          </p>
          {payload.map((entry: any, index: number) => (
            <p key={index} className="text-sm font-semibold" style={{ color: entry.color }}>
              {entry.name === 'usdPrice' ? 'USD: ' : 'EUR: '}
              {entry.name === 'usdPrice' ? formatPrice(entry.value, 'USD') : formatPrice(entry.value, 'EUR')}
            </p>
          ))}
        </div>
      );
    }
    return null;
  };

  return (
    <Card className={`w-full ${
      theme === 'dark' 
        ? 'bg-neutral-900/95 border-neutral-800/60 backdrop-blur-sm' 
        : 'bg-white/80 border-gray-200/50 backdrop-blur-sm'
    }`}>
      <CardHeader>
        <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
          <div>
            <CardTitle className={`text-xl font-bold flex items-center gap-2 ${
              theme === 'dark' ? 'text-white' : 'text-gray-900'
            }`}>
              <span className="text-yellow-500">₿</span> Bitcoin Price
            </CardTitle>
            <div className="flex flex-col gap-1 mt-2">
              {(viewMode === 'dual' || viewMode === 'usd') && (
                <div className="flex items-center gap-2">
                  <span className="text-lg font-bold text-green-600">
                    {formatPrice(currentUsdPrice, 'USD')}
                  </span>
                  <span className={`text-xs font-medium ${usdChange >= 0 ? 'text-green-600' : 'text-red-600'}`}>
                    {usdChange >= 0 ? '+' : ''}{usdChangePercent.toFixed(2)}%
                  </span>
                </div>
              )}
              {(viewMode === 'dual' || viewMode === 'eur') && (
                <div className="flex items-center gap-2">
                  <span className="text-lg font-bold text-blue-600">
                    {formatPrice(currentEurPrice, 'EUR')}
                  </span>
                  <span className={`text-xs font-medium ${eurChange >= 0 ? 'text-green-600' : 'text-red-600'}`}>
                    {eurChange >= 0 ? '+' : ''}{eurChangePercent.toFixed(2)}%
                  </span>
                </div>
              )}
            </div>
          </div>
          
          <div className="flex flex-col sm:flex-row gap-2">
            {/* View Mode Toggle */}
            <div className={`flex rounded-lg p-1 ${
              theme === 'dark' ? 'bg-neutral-800' : 'bg-gray-100'
            }`}>
              {VIEW_MODES.map((mode) => (
                <Button
                  key={mode.value}
                  variant={viewMode === mode.value ? "default" : "ghost"}
                  size="sm"
                  onClick={() => setViewMode(mode.value)}
                  className={`h-8 px-3 text-xs ${
                    viewMode === mode.value 
                      ? theme === 'dark' ? 'bg-neutral-700 text-white' : 'bg-white text-gray-900'
                      : theme === 'dark' ? 'text-gray-200 hover:bg-neutral-700' : 'text-gray-700 hover:bg-gray-50'
                  }`}
                >
                  {mode.label}
                </Button>
              ))}
            </div>

            {/* Time Period Toggle */}
            <div className={`flex rounded-lg p-1 ${
              theme === 'dark' ? 'bg-neutral-800' : 'bg-gray-100'
            }`}>
              {TIME_PERIODS.map((period) => (
                <Button
                  key={period.value}
                  variant={selectedPeriod === period.value ? "default" : "ghost"}
                  size="sm"
                  onClick={() => setSelectedPeriod(period.value)}
                  className={`h-8 px-3 ${
                    selectedPeriod === period.value 
                      ? theme === 'dark' ? 'bg-neutral-700 text-white' : 'bg-white text-gray-900'
                      : theme === 'dark' ? 'text-gray-200 hover:bg-neutral-700' : 'text-gray-700 hover:bg-gray-50'
                  }`}
                >
                  {period.label}
                </Button>
              ))}
            </div>
          </div>
        </div>
      </CardHeader>

      <CardContent>
        <div className="h-[400px] w-full">
          {isLoading() ? (
            <div className="flex items-center justify-center h-full">
              <div className={theme === 'dark' ? 'text-gray-200' : 'text-gray-500'}>
                Loading chart data...
              </div>
            </div>
          ) : error ? (
            <div className="flex items-center justify-center h-full">
              <div className="text-red-600">Error loading chart data: {error.message}</div>
            </div>
          ) : chartData.length === 0 ? (
            <div className="flex items-center justify-center h-full">
              <div className={theme === 'dark' ? 'text-gray-200' : 'text-gray-500'}>
                No chart data available
              </div>
            </div>
          ) : (
            <ResponsiveContainer width="100%" height="100%">
              <LineChart data={chartData} margin={{ top: 5, right: 30, left: 20, bottom: 5 }}>
                <CartesianGrid 
                  strokeDasharray="3 3" 
                  stroke={theme === 'dark' ? '#404040' : '#f0f0f0'} 
                />
                <XAxis 
                  dataKey="formattedDate"
                  fontSize={12}
                  stroke={theme === 'dark' ? '#a3a3a3' : '#666'}
                />
                <YAxis
                  fontSize={12}
                  stroke={theme === 'dark' ? '#a3a3a3' : '#666'}
                  tickFormatter={(value) => `$${(value / 1000).toFixed(0)}k`}
                />
                <Tooltip content={customTooltip} />
                <Legend />
                
                {(viewMode === 'dual' || viewMode === 'usd') && (
                  <Line
                    type="monotone"
                    dataKey="usdPrice"
                    stroke="#16A34A"
                    strokeWidth={2}
                    dot={false}
                    name="USD Price"
                    activeDot={{ r: 4, fill: "#16A34A" }}
                  />
                )}
                
                {(viewMode === 'dual' || viewMode === 'eur') && (
                  <Line
                    type="monotone"
                    dataKey="eurPrice"
                    stroke="#2563EB"
                    strokeWidth={2}
                    dot={false}
                    name="EUR Price"
                    activeDot={{ r: 4, fill: "#2563EB" }}
                  />
                )}
              </LineChart>
            </ResponsiveContainer>
          )}
        </div>
      </CardContent>
    </Card>
  );
}