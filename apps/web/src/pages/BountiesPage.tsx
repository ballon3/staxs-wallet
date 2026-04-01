import { useNavigate } from 'react-router-dom';
import { Button } from '../components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../components/ui/card';
import { ArrowLeft, Target } from 'lucide-react';

export default function BountiesPage() {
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
                <h1 className="text-3xl font-bold text-gray-900">Bounties</h1>
                <p className="text-sm text-gray-600">Manage and track workspace bounties</p>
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
              <div className="mx-auto mb-4 flex h-16 w-16 items-center justify-center rounded-full bg-purple-100">
                <Target className="h-8 w-8 text-purple-600" />
              </div>
              <CardTitle>Bounty System</CardTitle>
              <CardDescription>
                Create, manage, and track bounties within workspaces
              </CardDescription>
            </CardHeader>
            <CardContent className="text-center space-y-4">
              <div className="text-sm text-gray-600 bg-amber-50 border border-amber-200 rounded-lg p-4">
                <div className="font-medium text-amber-800 mb-2">Coming Soon</div>
                <div>
                  The bounty system is currently being developed. 
                  You'll be able to create, fund, and manage bounties for your workspace projects.
                </div>
              </div>
              
              <div className="space-y-2 text-sm text-gray-600">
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
      </main>
    </div>
  );
}