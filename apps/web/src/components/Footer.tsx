import React from 'react';
import { useTheme } from '../contexts/ThemeContext';
import { Button } from './ui/button';
import { ExternalLink, FileText, Code } from 'lucide-react';
import { API_BASE_URL } from '../lib/api';

const Footer: React.FC = () => {
  const { theme } = useTheme();

  const handleSwaggerClick = () => {
    window.open(`${API_BASE_URL}/swagger/index.html`, '_blank', 'noopener,noreferrer');
  };

  const handleDocsClick = () => {
    window.open('https://docs.staxs.dev', '_blank', 'noopener,noreferrer');
  };

  return (
    <footer className={`mt-auto py-6 px-4 border-t ${
      theme === 'dark'
        ? 'border-neutral-800/50'
        : 'border-gray-200/50'
    }`}>
      <div className="max-w-6xl mx-auto">
        {/* Desktop Layout */}
        <div className="hidden sm:flex justify-between items-center">
          <div className={`text-sm ${
            theme === 'dark' ? 'text-gray-500' : 'text-gray-400'
          }`}>
            staxs.dev © 2025
          </div>
          
          <div className="flex items-center gap-4">
            <Button
              variant="ghost"
              size="sm"
              onClick={handleSwaggerClick}
              className={`flex items-center gap-2 ${
                theme === 'dark'
                  ? 'text-gray-300 hover:text-white hover:bg-neutral-800'
                  : 'text-gray-600 hover:text-gray-900 hover:bg-gray-100'
              }`}
            >
              <Code className="h-4 w-4" />
              API Docs
              <ExternalLink className="h-3 w-3" />
            </Button>
            
            <div className={`w-px h-4 ${
              theme === 'dark' ? 'bg-neutral-700' : 'bg-gray-300'
            }`} />
            
            <Button
              variant="ghost"
              size="sm"
              onClick={handleDocsClick}
              className={`flex items-center gap-2 ${
                theme === 'dark'
                  ? 'text-gray-300 hover:text-white hover:bg-neutral-800'
                  : 'text-gray-600 hover:text-gray-900 hover:bg-gray-100'
              }`}
            >
              <FileText className="h-4 w-4" />
              Documentation
              <ExternalLink className="h-3 w-3" />
            </Button>
          </div>
        </div>

        {/* Mobile Layout */}
        <div className="flex flex-col sm:hidden">
          {/* Links at top, right-aligned, closer spacing */}
          <div className="flex flex-col items-end gap-2 mb-3">
            <Button
              variant="ghost"
              size="sm"
              onClick={handleSwaggerClick}
              className={`flex items-center gap-2 ${
                theme === 'dark'
                  ? 'text-gray-300 hover:text-white hover:bg-neutral-800'
                  : 'text-gray-600 hover:text-gray-900 hover:bg-gray-100'
              }`}
            >
              <Code className="h-4 w-4" />
              API Docs
              <ExternalLink className="h-3 w-3" />
            </Button>
            
            <Button
              variant="ghost"
              size="sm"
              onClick={handleDocsClick}
              className={`flex items-center gap-2 ${
                theme === 'dark'
                  ? 'text-gray-300 hover:text-white hover:bg-neutral-800'
                  : 'text-gray-600 hover:text-gray-900 hover:bg-gray-100'
              }`}
            >
              <FileText className="h-4 w-4" />
              Documentation
              <ExternalLink className="h-3 w-3" />
            </Button>
          </div>
          
          {/* Copyright at bottom, left-aligned */}
          <div className={`text-sm ${
            theme === 'dark' ? 'text-gray-500' : 'text-gray-400'
          }`}>
            staxs.dev © 2025
          </div>
        </div>
      </div>
    </footer>
  );
};

export default Footer;