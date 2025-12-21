// Reka.Bet - Bet Slip Management
// Volcanic Dark Theme

// Initialize bet slip from local storage on page load
document.addEventListener('DOMContentLoaded', function () {
    renderSlip();
});

// Add bet to slip
function addToSlip(matchId, selection, odd, matchName) {
    // Get current slip from localStorage
    let betSlip = JSON.parse(localStorage.getItem('betSlip')) || [];

    // Check if match already exists in slip
    const existingBetIndex = betSlip.findIndex(bet => bet.matchId === matchId);

    if (existingBetIndex !== -1) {
        // Update existing bet
        betSlip[existingBetIndex] = {
            matchId: matchId,
            selection: selection,
            odd: parseFloat(odd),
            matchName: matchName
        };
    } else {
        // Add new bet
        betSlip.push({
            matchId: matchId,
            selection: selection,
            odd: parseFloat(odd),
            matchName: matchName
        });
    }

    // Save to localStorage
    localStorage.setItem('betSlip', JSON.stringify(betSlip));

    // Re-render slip
    renderSlip();

    // Show success toast
    showToast('Bahis kupona eklendi!', 'success');
}

// Remove bet from slip
function removeFromSlip(matchId) {
    let betSlip = JSON.parse(localStorage.getItem('betSlip')) || [];
    betSlip = betSlip.filter(bet => bet.matchId !== matchId);
    localStorage.setItem('betSlip', JSON.stringify(betSlip));
    renderSlip();
    showToast('Bahis kupondan çıkarıldı', 'info');
}

// Clear entire slip
function clearSlip() {
    localStorage.removeItem('betSlip');
    renderSlip();
    showToast('Kupon temizlendi', 'info');
}

// Render bet slip
function renderSlip() {
    const container = document.getElementById('bet-slip-container');
    if (!container) return;

    const betSlip = JSON.parse(localStorage.getItem('betSlip')) || [];

    if (betSlip.length === 0) {
        // Empty state
        container.innerHTML = `
            <div class="text-center py-12">
                <svg class="w-16 h-16 mx-auto text-gray-600 mb-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"></path>
                </svg>
                <p class="text-gray-400 text-sm">Kuponunuz boş</p>
                <p class="text-gray-500 text-xs mt-2">Bahis eklemek için<br/>maçlara oran seçin</p>
            </div>
        `;
        return;
    }

    // Calculate total odds
    const totalOdds = betSlip.reduce((acc, bet) => acc * bet.odd, 1);

    // Build HTML
    let html = `
        <div class="space-y-4">
            <!-- Header -->
            <div class="flex items-center justify-between border-b border-white/10 pb-3">
                <h3 class="text-white font-bold flex items-center">
                    <svg class="w-5 h-5 mr-2 text-magma" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"></path>
                    </svg>
                    KUPONUM
                </h3>
                <button onclick="clearSlip()" class="text-red-400 hover:text-red-300 text-xs font-semibold">
                    TEMİZLE
                </button>
            </div>
            
            <!-- Bet Items -->
            <div class="space-y-2">
    `;

    betSlip.forEach(bet => {
        html += `
            <div class="bg-void border border-white/10 rounded-lg p-3 hover:border-magma/30 transition-all">
                <div class="flex items-start justify-between mb-2">
                    <p class="text-white text-sm font-medium flex-1">${bet.matchName}</p>
                    <button onclick="removeFromSlip(${bet.matchId})" class="text-gray-500 hover:text-red-400 ml-2">
                        <svg class="w-4 h-4" fill="currentColor" viewBox="0 0 20 20">
                            <path fill-rule="evenodd" d="M4.293 4.293a1 1 0 011.414 0L10 8.586l4.293-4.293a1 1 0 111.414 1.414L11.414 10l4.293 4.293a1 1 0 01-1.414 1.414L10 11.414l-4.293 4.293a1 1 0 01-1.414-1.414L8.586 10 4.293 5.707a1 1 0 010-1.414z" clip-rule="evenodd"></path>
                        </svg>
                    </button>
                </div>
                <div class="flex items-center justify-between">
                    <span class="bg-magma/20 text-magma px-2 py-1 rounded text-xs font-bold">${bet.selection}</span>
                    <span class="font-mono font-bold text-white">${bet.odd.toFixed(2)}</span>
                </div>
            </div>
        `;
    });

    html += `
            </div>
            
            <!-- Stake Input -->
            <div class="space-y-3">
                <div>
                    <label class="text-gray-400 text-xs mb-2 block">Bahis Tutarı (TL)</label>
                    <input 
                        type="number" 
                        id="stake-input" 
                        value="10" 
                        min="1" 
                        step="10"
                        onchange="updateTotal()"
                        oninput="updateTotal()"
                        class="w-full bg-void text-white font-mono font-bold text-lg px-4 py-3 rounded border border-white/10 focus:outline-none focus:ring-1 focus:ring-magma focus:border-magma"
                        placeholder="10.00"
                    />
                </div>
                
                <!-- Total Odds -->
                <div class="bg-void border border-white/10 rounded-lg p-3">
                    <div class="flex items-center justify-between text-sm mb-2">
                        <span class="text-gray-400">Toplam Oran</span>
                        <span class="font-mono font-bold text-magma">${totalOdds.toFixed(2)}</span>
                    </div>
                    <div class="flex items-center justify-between">
                        <span class="text-white font-semibold">Tahmini Kazanç</span>
                        <span id="potential-win" class="font-mono font-bold text-green-500 text-xl">0.00 TL</span>
                    </div>
                </div>
                
                <!-- Place Bet Button -->
                <button 
                    onclick="placeBet()"
                    class="w-full bg-magma hover:bg-magma/90 text-white font-bold py-4 rounded-lg transition-all transform hover:scale-105 active:scale-95">
                    KUPONU ONAYLA
                </button>
            </div>
        </div>
    `;

    container.innerHTML = html;

    // Update total calculation
    updateTotal();
}

// Update potential winnings
function updateTotal() {
    const betSlip = JSON.parse(localStorage.getItem('betSlip')) || [];
    const stakeInput = document.getElementById('stake-input');
    const potentialWinElement = document.getElementById('potential-win');

    if (!stakeInput || !potentialWinElement) return;

    const stake = parseFloat(stakeInput.value) || 0;
    const totalOdds = betSlip.reduce((acc, bet) => acc * bet.odd, 1);
    const potentialWin = stake * totalOdds;

    potentialWinElement.textContent = potentialWin.toFixed(2) + ' TL';
}

// Place bet (submit to backend)
function placeBet() {
    const betSlip = JSON.parse(localStorage.getItem('betSlip')) || [];
    const stakeInput = document.getElementById('stake-input');

    if (betSlip.length === 0) {
        showToast('Kuponunuzda bahis bulunmamaktadır!', 'error');
        return;
    }

    const stake = parseFloat(stakeInput.value) || 0;

    if (stake <= 0) {
        showToast('Geçerli bir bahis tutarı giriniz!', 'error');
        return;
    }

    const totalOdds = betSlip.reduce((acc, bet) => acc * bet.odd, 1);

    // Prepare data
    const couponData = {
        bahisTutari: stake,
        toplamOran: totalOdds,
        detaylar: betSlip.map(bet => ({
            macId: bet.matchId,
            secim: bet.selection,
            oran: bet.odd
        }))
    };

    // Send to backend
    fetch('/Bet/PlaceBet', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value || ''
        },
        body: JSON.stringify(couponData)
    })
        .then(response => {
            if (!response.ok) {
                throw new Error('Kupon oluşturulamadı');
            }
            return response.json();
        })
        .then(data => {
            if (data.success) {
                // Clear slip on success
                clearSlip();
                showToast('Kupon başarıyla oluşturuldu!', 'success');

                // Optionally redirect to profile/coupons
                setTimeout(() => {
                    window.location.href = '/Profile';
                }, 1500);
            } else {
                showToast(data.message || 'Bir hata oluştu', 'error');
            }
        })
        .catch(error => {
            console.error('Error:', error);
            showToast('Kupon oluşturulurken hata oluştu: ' + error.message, 'error');
        });
}

// Toast notification system
function showToast(message, type = 'info') {
    // Remove existing toast if any
    const existingToast = document.getElementById('toast-notification');
    if (existingToast) {
        existingToast.remove();
    }

    // Color mapping
    const colors = {
        success: 'bg-green-500',
        error: 'bg-red-500',
        info: 'bg-blue-500',
        warning: 'bg-yellow-500'
    };

    const bgColor = colors[type] || colors.info;

    // Create toast
    const toast = document.createElement('div');
    toast.id = 'toast-notification';
    toast.className = `fixed top-20 right-4 ${bgColor} text-white px-6 py-4 rounded-lg shadow-xl z-[60] animate-fade-in-down max-w-sm`;
    toast.innerHTML = `
        <div class="flex items-center space-x-3">
            <svg class="w-6 h-6" fill="currentColor" viewBox="0 0 20 20">
                <path fill-rule="evenodd" d="M18 10a8 8 0 11-16 0 8 8 0 0116 0zm-7-4a1 1 0 11-2 0 1 1 0 012 0zM9 9a1 1 0 000 2v3a1 1 0 001 1h1a1 1 0 100-2v-3a1 1 0 00-1-1H9z" clip-rule="evenodd"></path>
            </svg>
            <p class="font-semibold">${message}</p>
        </div>
    `;

    document.body.appendChild(toast);

    // Auto remove after 3 seconds
    setTimeout(() => {
        toast.style.opacity = '0';
        toast.style.transform = 'translateY(-20px)';
        toast.style.transition = 'all 0.3s ease';
        setTimeout(() => toast.remove(), 300);
    }, 3000);
}

// Add CSS for toast animation
const style = document.createElement('style');
style.textContent = `
    @keyframes fade-in-down {
        from {
            opacity: 0;
            transform: translateY(-20px);
        }
        to {
            opacity: 1;
            transform: translateY(0);
        }
    }
    .animate-fade-in-down {
        animation: fade-in-down 0.3s ease;
    }
`;
document.head.appendChild(style);
