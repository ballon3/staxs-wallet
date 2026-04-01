import { useNavigate } from 'react-router-dom';
import { Button } from '../components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../components/ui/card';
import { ArrowLeft, Target } from 'lucide-react';
import { useTheme } from '../contexts/ThemeContext';

export default function BountiesPage() {
  const navigate = useNavigate();
  const { theme } = useTheme();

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
        <Card 
          className={`max-w-md mx-auto ${
            theme === 'dark' 
              ? 'bg-neutral-900/95 border-neutral-800/60 backdrop-blur-sm' 
              : 'bg-white/80 border-gray-200/50 backdrop-blur-sm'
          }`}
        >
          <CardHeader className="text-center">
            <div className={`mx-auto mb-4 flex h-16 w-16 items-center justify-center rounded-full ${
              theme === 'dark' ? 'bg-neutral-800' : 'bg-purple-100'
            }`}>
              <Target className="h-8 w-8 text-purple-600" />
            </div>
            <CardTitle className={theme === 'dark' ? 'text-white' : 'text-gray-900'}>
              Bounty System
            </CardTitle>
            <CardDescription className={theme === 'dark' ? 'text-gray-300' : 'text-gray-600'}>
              Create, manage, and track bounties within workspaces
            </CardDescription>
          </CardHeader>
          <CardContent className="text-center space-y-4">
            <div className={`text-sm rounded-lg p-4 ${
              theme === 'dark' 
                ? 'text-gray-300 bg-neutral-800/60 border border-neutral-700' 
                : 'text-gray-600 bg-amber-50 border border-amber-200'
            }`}>
              <div className={`font-medium mb-2 ${
                theme === 'dark' ? 'text-gray-200' : 'text-amber-800'
              }`}>
                Coming Soon
              </div>
              <div>
                The bounty system is currently being developed. 
                You'll be able to create, fund, and manage bounties for your workspace projects.
              </div>
            </div>
            
            <div className={`space-y-2 text-sm ${
              theme === 'dark' ? 'text-gray-300' : 'text-gray-600'
            }`}>
              <div className="text-left">
                <strong>Planned Features:</strong>
              </div>
              <ul className="text-left list-disc list-inside space-y-1">
                <li>Create and manage bounties</li>
                <li>Fund bounties from wallet balance</li>
                <li>Assign bounties to contributors</li>
                <li>Track bounty completion status</li>
                <li>Automatic payment on completion</li>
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
    </div>
  );
}
