import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import SendMoneyForm from '../components/SendMoneyForm';
import { Card } from '../components/ui/card';
import { Button } from '../components/ui/button';

export default function SendPage() {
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
          <h2 className="text-xl font-semibold text-gray-900 mb-2">Money Sent Successfully!</h2>
          <p className="text-gray-600 mb-4">
            Your payment has been processed successfully. You will be redirected to the dashboard shortly.
          </p>
          <Button onClick={() => navigate('/dashboard')} className="w-full">
            Go to Dashboard
          </Button>
        </Card>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-50 flex items-center justify-center p-4">
      <div className="w-full max-w-md">
        <SendMoneyForm onSuccess={handleSuccess} onCancel={handleCancel} />
      </div>
    </div>
  );
}