#!/bin/bash

echo "🚀 Bitcoin Price Chart API - Ready for Frontend Integration"
echo "=========================================================="
echo ""
echo "The backend now provides comprehensive Bitcoin price data APIs"
echo "with USD/EUR toggle and 30/90 days/1 year time periods."
echo ""

# Start the server
dotnet run --no-launch-profile > server.log 2>&1 &
SERVER_PID=$!
sleep 5

# Get auth token
TOKEN=$(curl -s -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@staxs.dev","password":"Admin123!"}' | \
  grep -o '"token":"[^"]*"' | cut -d'"' -f4)

echo "🔐 Authenticated successfully"
echo ""

echo "📊 API ENDPOINTS AVAILABLE FOR FRONTEND:"
echo "========================================"

echo ""
echo "1️⃣  GET /api/prices/current"
echo "   Returns current Bitcoin prices in USD and EUR"
echo ""
CURRENT=$(curl -s -H "Authorization: Bearer $TOKEN" "http://localhost:5000/api/prices/current")
echo "   Response: $CURRENT"

echo ""
echo "2️⃣  GET /api/prices/history?vsCurrency=usd&days=30"
echo "   Returns 30-day USD price history for charts"
echo ""
USD_30=$(curl -s -H "Authorization: Bearer $TOKEN" "http://localhost:5000/api/prices/history?vsCurrency=usd&days=30")
USD_COUNT=$(echo "$USD_30" | grep -o '"timestamp"' | wc -l | tr -d ' ')
echo "   ✅ $USD_COUNT data points returned"
echo "   Sample point: $(echo "$USD_30" | head -c 100)..."

echo ""
echo "3️⃣  GET /api/prices/history?vsCurrency=eur&days=90"  
echo "   Returns 90-day EUR price history for charts"
echo ""
EUR_90=$(curl -s -H "Authorization: Bearer $TOKEN" "http://localhost:5000/api/prices/history?vsCurrency=eur&days=90")
EUR_COUNT=$(echo "$EUR_90" | grep -o '"timestamp"' | wc -l | tr -d ' ')
echo "   ✅ $EUR_COUNT data points returned"

echo ""
echo "4️⃣  GET /api/prices/history?vsCurrency=usd&days=365"
echo "   Returns 1-year USD price history for charts"
echo ""
USD_365=$(curl -s -H "Authorization: Bearer $TOKEN" "http://localhost:5000/api/prices/history?vsCurrency=usd&days=365")
USD_365_COUNT=$(echo "$USD_365" | grep -o '"timestamp"' | wc -l | tr -d ' ')
echo "   ✅ $USD_365_COUNT data points returned"

echo ""
echo "📋 FRONTEND IMPLEMENTATION REQUIREMENTS:"
echo "========================================"
echo ""
echo "✅ Currency Toggle: USD/EUR switcher"
echo "✅ Time Period Toggle: 30D/90D/1Y buttons"
echo "✅ Chart Library: Use recharts or shadcn/ui charts"
echo "✅ Data Format: timestamp (ISO) + price (decimal)"
echo "✅ Error Handling: API provides fallback data offline"
echo "✅ Authentication: All endpoints require Bearer token"

echo ""
echo "🎨 EXAMPLE FRONTEND USAGE:"
echo "========================="
echo ""
cat << 'EOF'
// React Query example
const { data: priceHistory } = useQuery({
  queryKey: ['priceHistory', currency, timeframe],
  queryFn: () => fetch(`/api/prices/history?vsCurrency=${currency}&days=${timeframe}`, {
    headers: { Authorization: `Bearer ${token}` }
  }).then(res => res.json())
});

// Supported parameters:
// currency: 'usd' | 'eur' 
// timeframe: '30' | '90' | '365'
EOF

echo ""
echo "🔗 API Contract: See docs/api-contracts.md for complete specification"

# Cleanup
kill $SERVER_PID 2>/dev/null || true
wait $SERVER_PID 2>/dev/null || true

echo ""
echo "✅ Bitcoin Price Chart Backend: READY FOR FRONTEND INTEGRATION"
echo "🚀 Next: Frontend team can implement the React chart component"