import { useNavigate } from 'react-router-dom';
import { Button } from '../components/ui/button';
import { ArrowLeft, Send } from 'lucide-react';
import PaymentHistory from '../components/PaymentHistory';
import { useTheme } from '../contexts/ThemeContext';

export default function PaymentsPage() {
  const navigate = useNavigate();
  const { theme } = useTheme();

  return (
    <div className="min-h-screen dotted-bg">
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

      {/* Quick Send Button */}
      <div className="absolute top-4 right-4 z-10">
        <Button
          onClick={() => navigate('/send')}
          className={`flex items-center gap-2 ${
            theme === 'dark' 
              ? 'border-neutral-700 text-white hover:bg-neutral-800' 
              : 'bg-white/90 border-gray-300 text-gray-900 hover:bg-gray-50'
          }`}
          style={{
            background: theme === 'dark' ? 'rgba(23, 23, 23, 0.9)' : 'rgba(255, 255, 255, 0.9)',
            backdropFilter: 'blur(12px)',
            WebkitBackdropFilter: 'blur(12px)',
          }}
        >
          <Send className="h-4 w-4" />
          Send Money
        </Button>
      </div>

      {/* Main Content */}
      <div className="min-h-screen pt-20 pb-8 px-4">
        <div className="max-w-4xl mx-auto">
          <PaymentHistory />
        </div>
      </div>
    </div>
  );
}