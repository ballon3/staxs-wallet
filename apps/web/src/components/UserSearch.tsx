import { useState, useEffect } from 'react';
import { useQuery } from '@tanstack/react-query';
import { p2pApi } from '../lib/api';
import type { UserSearchResult } from '../types/api';
import { Input } from './ui/input';
import { Card } from './ui/card';
import { useTheme } from '../contexts/ThemeContext';

interface UserSearchProps {
  onUserSelect: (user: UserSearchResult | null) => void;
  selectedUser?: UserSearchResult | null;
  placeholder?: string;
}

// Custom hook for debounced value
function useDebounce<T>(value: T, delay: number): T {
  const [debouncedValue, setDebouncedValue] = useState<T>(value);

  useEffect(() => {
    const handler = setTimeout(() => {
      setDebouncedValue(value);
    }, delay);

    return () => {
      clearTimeout(handler);
    };
  }, [value, delay]);

  return debouncedValue;
}

export default function UserSearch({ onUserSelect, selectedUser, placeholder = "Search for users by username or email..." }: UserSearchProps) {
  const { theme } = useTheme();
  const [searchQuery, setSearchQuery] = useState('');
  const debouncedQuery = useDebounce(searchQuery, 300); // 300ms delay

  // Only search if query has at least 2 characters
  const shouldSearch = debouncedQuery.trim().length >= 2;

  const { data: searchResults = [], isLoading, error } = useQuery({
    queryKey: ['userSearch', debouncedQuery],
    queryFn: () => p2pApi.searchUsers(debouncedQuery),
    enabled: shouldSearch,
  });

  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setSearchQuery(e.target.value);
  };

  const handleUserClick = (user: UserSearchResult) => {
    onUserSelect(user);
    setSearchQuery(''); // Clear search after selection
  };

  return (
    <div className="space-y-4">
      <div className="relative">
        <Input
          type="text"
          placeholder={placeholder}
          value={searchQuery}
          onChange={handleInputChange}
          className={`w-full ${
            theme === 'dark'
              ? 'bg-neutral-800/60 border-neutral-700 text-white placeholder-gray-400'
              : 'bg-white border-gray-300'
          }`}
        />
        
        {/* Show loading indicator */}
        {isLoading && (
          <div className="absolute right-3 top-1/2 transform -translate-y-1/2">
            <div className={`animate-spin rounded-full h-4 w-4 border-b-2 ${
              theme === 'dark' ? 'border-gray-200' : 'border-gray-900'
            }`}></div>
          </div>
        )}
      </div>

      {/* Show selected user if any */}
      {selectedUser && !searchQuery && (
        <Card className={`p-4 ${theme === 'dark' ? 'bg-neutral-900/95 border-neutral-800/60' : ''}`}>
          <div className="flex items-center justify-between">
            <div>
              <div className={`font-medium ${theme === 'dark' ? 'text-white' : ''}`}>{selectedUser.username}</div>
              <div className={`text-sm ${theme === 'dark' ? 'text-gray-300' : 'text-gray-600'}`}>{selectedUser.email}</div>
            </div>
            <button
              onClick={() => onUserSelect(null)}
              className="text-red-500 hover:text-red-700 text-sm"
            >
              Remove
            </button>
          </div>
        </Card>
      )}

      {/* Show search results */}
      {searchQuery && shouldSearch && !isLoading && (
        <div className="space-y-2">
          {error && (
            <div className="text-red-500 text-sm p-2">
              Error searching users: {error instanceof Error ? error.message : 'Unknown error'}
            </div>
          )}
          
          {searchResults.length > 0 && (
            <div className="space-y-2">
              <div className={`text-sm ${theme === 'dark' ? 'text-gray-300' : 'text-gray-600'}`}>Search Results:</div>
              {searchResults.map((user) => (
                <Card 
                  key={user.id}
                  className={`p-3 cursor-pointer transition-colors ${
                    theme === 'dark'
                      ? 'bg-neutral-900/95 border-neutral-800/60 hover:bg-neutral-800/60'
                      : 'hover:bg-gray-50'
                  }`}
                  onClick={() => handleUserClick(user)}
                >
                  <div className="flex items-center space-x-3">
                    <div className={`w-8 h-8 rounded-full flex items-center justify-center ${
                      theme === 'dark' ? 'bg-neutral-800' : 'bg-gray-200'
                    }`}>
                      <span className={`text-sm font-medium ${
                        theme === 'dark' ? 'text-gray-200' : 'text-gray-600'
                      }`}>
                        {user.username.charAt(0).toUpperCase()}
                      </span>
                    </div>
                    <div>
                      <div className={`font-medium ${theme === 'dark' ? 'text-white' : ''}`}>{user.username}</div>
                      <div className={`text-sm ${theme === 'dark' ? 'text-gray-300' : 'text-gray-600'}`}>{user.email}</div>
                    </div>
                  </div>
                </Card>
              ))}
            </div>
          )}
          
          {searchResults.length === 0 && !error && (
            <div className={`text-sm p-2 ${theme === 'dark' ? 'text-gray-400' : 'text-gray-500'}`}>
              No users found matching "{debouncedQuery}"
            </div>
          )}
        </div>
      )}

      {/* Show hint when query is too short */}
      {searchQuery && !shouldSearch && (
        <div className={`text-sm p-2 ${theme === 'dark' ? 'text-gray-400' : 'text-gray-500'}`}>
          Type at least 2 characters to search...
        </div>
      )}
    </div>
  );
}
