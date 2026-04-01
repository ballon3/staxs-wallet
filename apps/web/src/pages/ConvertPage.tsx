import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import ConversionForm from '../components/ConversionForm';
import { Card } from '../components/ui/card';
import { Button } from '../components/ui/button';
import { ArrowLeft } from 'lucide-react';
import { useTheme } from '../contexts/ThemeContext';

export default function ConvertPage() {
  const navigate = useNavigate();
  const { theme } = useTheme();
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
      <div
        className="min-h-screen"
        style={{
          backgroundColor: theme === 'dark' ? '#1f1f1f' : '#fafafa',
          backgroundImage: theme === 'dark'
            ? 'radial-gradient(circle, #374151 1.2px, transparent 1.2px)'
            : 'radial-gradient(circle, #d1d5db 1.2px, transparent 1.2px)',
          backgroundSize: '20px 20px'
        }}
      >
        {/* Navigation */}
        <div className="absolute top-4 left-4 z-10">
          <Button
            variant="ghost"
            onClick={() => navigate('/dashboard')}
            className={`flex items-center gap-2 ${
              theme === 'dark' 
                ? 'text-white hover:bg-gray-800' 
                : 'text-gray-700 hover:bg-gray-100'
            }`}
          >
            <ArrowLeft className="h-4 w-4" />
            Back to Dashboard
          </Button>
        </div>

        {/* Success Content */}
        <div className="min-h-screen flex items-center justify-center p-4">
          <Card 
            className={`p-8 max-w-md mx-auto text-center ${
              theme === 'dark' 
                ? 'bg-neutral-900/95 border-neutral-800/60 backdrop-blur-sm' 
                : 'bg-white/80 border-gray-200/50 backdrop-blur-sm'
            }`}
          >
            <div className="text-green-600 text-6xl mb-4">✓</div>
            <h2 className={`text-xl font-semibold mb-2 ${
              theme === 'dark' ? 'text-white' : 'text-gray-900'
            }`}>
              Conversion Successful!
            </h2>
            <p className={`mb-4 ${
              theme === 'dark' ? 'text-gray-300' : 'text-gray-600'
            }`}>
              Your currency conversion has been completed successfully. You will be redirected to the dashboard shortly.
            </p>
            <Button onClick={() => navigate('/dashboard')} className="w-full">
              Go to Dashboard
            </Button>
          </Card>
        </div>
      </div>
    );
  }

  return (
    <div
      className="min-h-screen"
      style={{
        backgroundColor: theme === 'dark' ? '#1f1f1f' : '#fafafa',
        backgroundImage: theme === 'dark'
          ? 'radial-gradient(circle, #374151 1.2px, transparent 1.2px)'
          : 'radial-gradient(circle, #d1d5db 1.2px, transparent 1.2px)',
        backgroundSize: '20px 20px'
      }}
    >
      {/* Navigation */}
      <div className="absolute top-4 left-4 z-10">
        <Button
          variant="ghost"
          onClick={() => navigate('/dashboard')}
          className={`flex items-center gap-2 ${
            theme === 'dark' 
              ? 'text-white hover:bg-gray-800' 
              : 'text-gray-700 hover:bg-gray-100'
          }`}
        >
          <ArrowLeft className="h-4 w-4" />
          Back to Dashboard
        </Button>
      </div>

      {/* Main Content */}
      <div className="min-h-screen flex items-center justify-center p-4">
        <div className="w-full max-w-md">
          <ConversionForm onSuccess={handleSuccess} onCancel={handleCancel} />
        </div>
      </div>
    </div>
  );
}
