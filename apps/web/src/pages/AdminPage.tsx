import { useNavigate } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import { Button } from '../components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../components/ui/card';
import { ArrowLeft, Shield, AlertTriangle } from 'lucide-react';

export default function AdminPage() {
  const navigate = useNavigate();
  const { user } = useAuth();

  // Check if user has admin role
  const isAdmin = user?.role === 'admin';

  if (!isAdmin) {
    return (
      <div className="min-h-screen bg-gray-50 flex items-center justify-center">
        <Card className="max-w-md mx-auto">
          <CardHeader className="text-center">
            <div className="mx-auto mb-4 flex h-16 w-16 items-center justify-center rounded-full bg-red-100">
              <AlertTriangle className="h-8 w-8 text-red-600" />
            </div>
            <CardTitle>Access Denied</CardTitle>
            <CardDescription>
              You don't have permission to access the admin panel
            </CardDescription>
          </CardHeader>
          <CardContent className="text-center">
            <div className="text-sm text-gray-600 mb-4">
              Only administrators can access this page. Please contact your system administrator if you believe this is an error.
            </div>
            <Button 
              onClick={() => navigate('/dashboard')} 
              className="w-full"
            >
              Return to Dashboard
            </Button>
          </CardContent>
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
                <h1 className="text-3xl font-bold text-gray-900">Admin Panel</h1>
                <p className="text-sm text-gray-600">Manage users and system settings</p>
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
                <Shield className="h-8 w-8 text-blue-600" />
              </div>
              <CardTitle>Admin Controls</CardTitle>
              <CardDescription>
                User management and system administration tools
              </CardDescription>
            </CardHeader>
            <CardContent className="text-center space-y-4">
              <div className="text-sm text-gray-600 bg-amber-50 border border-amber-200 rounded-lg p-4">
                <div className="font-medium text-amber-800 mb-2">Coming Soon</div>
                <div>
                  Admin functionality is currently being developed. 
                  You'll have full control over user management and system settings.
                </div>
              </div>
              
              <div className="space-y-2 text-sm text-gray-600">
                <div className="text-left">
                  <strong>Planned Features:</strong>
                </div>
                <ul className="text-left list-disc list-inside space-y-1">
                  <li>Ban/unban user accounts</li>
                  <li>Freeze/unfreeze user accounts</li>
                  <li>Top-up user balances</li>
                  <li>View system audit logs</li>
                  <li>Manage exchange rates</li>
                  <li>System health monitoring</li>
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