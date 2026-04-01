import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import ConversionForm from '../components/ConversionForm';
import { Card } from '../components/ui/card';
import { Button } from '../components/ui/button';
import { ArrowLeft } from 'lucide-react';

export default function ConvertPage() {
  const navigate = useNavigate();
  const [showSuccessMessage, setShowSuccessMessage] = useState(false);

  const handleSuccess = () => {
    setShowSuccessMessage(true);
    // Auto-hide success message and redirect after 3 seconds
    setTimeout(() => {
      setShowSuccessMessage(false);
      navigate('/dashboard');
    }, 3000);
  };

  const handleCancel = () => {
    navigate('/dashboard');
  };

  if (showSuccessMessage) {
    return (
      <div className="min-h-screen bg-gray-50 flex items-center justify-center p-4">
        <Card className="p-8 max-w-md mx-auto text-center">
          <div className="text-green-600 text-6xl mb-4">✓</div>
          <h2 className="text-xl font-semibold text-gray-900 mb-2">Conversion Successful!</h2>
          <p className="text-gray-600 mb-4">
            Your currency conversion has been completed successfully. You will be redirected to the dashboard shortly.
          </p>
          <Button onClick={() => navigate('/dashboard')} className="w-full">
            Go to Dashboard
          </Button>
        </Card>
      </div>
    );
  }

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
          <ConversionForm onSuccess={handleSuccess} onCancel={handleCancel} />
        </div>
      </main>
    </div>
  );
}