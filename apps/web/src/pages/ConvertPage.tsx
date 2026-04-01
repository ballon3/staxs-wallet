import { useNavigate } from 'react-router-dom';
import { Button } from '../components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../components/ui/card';
import { ArrowLeft, ArrowUpDown } from 'lucide-react';

export default function ConvertPage() {
  const navigate = useNavigate();

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Header */}
      <header className="bg-white shadow">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="flex justify-between items-center py-6">
            <div className="flex items-center gap-4">
              <Button
                variant="ghost"
                onClick={() => navigate('/dashboard')}
                className="flex items-center gap-2"
              >
                <ArrowLeft className="h-4 w-4" />
                Back to Dashboard
              </Button>
              <div>
                <h1 className="text-3xl font-bold text-gray-900">Convert Currency</h1>
                <p className="text-sm text-gray-600">Convert between your wallet currencies</p>
              </div>
            </div>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="max-w-7xl mx-auto py-6 sm:px-6 lg:px-8">
        <div className="px-4 py-6 sm:px-0">
          <Card className="max-w-md mx-auto">
            <CardHeader className="text-center">
              <div className="mx-auto mb-4 flex h-16 w-16 items-center justify-center rounded-full bg-blue-100">
                <ArrowUpDown className="h-8 w-8 text-blue-600" />
              </div>
              <CardTitle>Currency Conversion</CardTitle>
              <CardDescription>
                Convert between your BTC, USD, and EUR balances
              </CardDescription>
            </CardHeader>
            <CardContent className="text-center space-y-4">
              <div className="text-sm text-gray-600 bg-amber-50 border border-amber-200 rounded-lg p-4">
                <div className="font-medium text-amber-800 mb-2">Coming Soon</div>
                <div>
                  Currency conversion functionality is currently being developed. 
                  You'll be able to convert between BTC, USD, and EUR using real-time exchange rates.
                </div>
              </div>
              
              <div className="space-y-2 text-sm text-gray-600">
                <div className="text-left">
                  <strong>Planned Features:</strong>
                </div>
                <ul className="text-left list-disc list-inside space-y-1">
                  <li>Convert between BTC, USD, and EUR</li>
                  <li>Real-time exchange rate display</li>
                  <li>Conversion preview with fees</li>
                  <li>Transaction history tracking</li>
                </ul>
              </div>

              <Button 
                onClick={() => navigate('/dashboard')} 
                className="w-full mt-6"
              >
                Return to Dashboard
              </Button>
            </CardContent>
          </Card>
        </div>
      </main>
    </div>
  );
}