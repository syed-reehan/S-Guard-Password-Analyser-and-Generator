(function () {
  'use strict';

  // ---------- DOM ----------
  var passwordInput = document.getElementById('passwordInput');
  var toggleVisibility = document.getElementById('toggleVisibility');
  var scorePercent = document.getElementById('scorePercent');
  var statusTitle = document.getElementById('statusTitle');
  var statusDesc = document.getElementById('statusDesc');
  var gaugeValue = document.getElementById('gaugeValue');
  var horizontalFill = document.getElementById('horizontalFill');
  var suggestionList = document.getElementById('suggestionList');
  var suggestedPassword = document.getElementById('suggestedPassword');
  var generateBtn = document.getElementById('generateBtn');
  var settingsGenerate = document.getElementById('settingsGenerate');
  var settingsPreview = document.getElementById('settingsPreview');
  var settingsPreviewValue = document.getElementById('settingsPreviewValue');
  var copyBtn = document.getElementById('copyBtn');
  var toast = document.getElementById('toast');

  var lengthRange = document.getElementById('lengthRange');
  var lengthValue = document.getElementById('lengthValue');
  var optUpper = document.getElementById('optUpper');
  var optNumbers = document.getElementById('optNumbers');
  var optSymbols = document.getElementById('optSymbols');

  // ---------- Constants ----------
  var LOWER = 'abcdefghijklmnopqrstuvwxyz';
  var UPPER = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ';
  var DIGITS = '0123456789';
  var SYMBOLS = '!@#$%^&*()-_=+[]{}|;:,.<>?';
  var GAUGE_CIRCUMFERENCE = 364.42;
  gaugeValue.style.strokeDasharray = GAUGE_CIRCUMFERENCE.toFixed(2);
  gaugeValue.style.strokeDashoffset = GAUGE_CIRCUMFERENCE.toFixed(2);

  var COMMON = [
    'password', '123456', '12345678', '123456789', '12345', 'qwerty',
    'abc123', 'password1', '111111', '123123', 'admin', 'letmein',
    'welcome', 'monkey', 'dragon', 'iloveyou', '000000', 'qwerty123',
    '1q2w3e4r', 'passw0rd'
  ];

  var toastTimer = null;
  var lastSuggested = '';

  // ---------- Analysis ----------
  function analyse(password) {
    var hasUpper = /[A-Z]/.test(password);
    var hasLower = /[a-z]/.test(password);
    var hasDigit = /[0-9]/.test(password);
    var hasSymbol = /[^A-Za-z0-9\s]/.test(password);
    var hasSpace = /\s/.test(password);
    var length = password.length;

    var unique = {};
    var uniqueCount = 0;
    for (var i = 0; i < password.length; i++) {
      var ch = password.charAt(i);
      if (!unique[ch]) { unique[ch] = true; uniqueCount++; }
    }
    var uniquenessRatio = length ? uniqueCount / length : 0;

    var hasRepeat = /(.)\1\1/.test(password);
    var hasSequence = hasSequentialChars(password);
    var isCommon = isCommonPassword(password);
    var isSameChar = length > 0 && new RegExp('^(.)\\1{' + (length - 1) + '}$').test(password);

    var score = 0;
    if (length >= 16) score += 40;
    else if (length >= 12) score += 32;
    else if (length >= 10) score += 24;
    else if (length >= 8) score += 16;
    else if (length >= 6) score += 8;
    else if (length > 0) score += 4;

    var variety = (hasUpper ? 1 : 0) + (hasLower ? 1 : 0) + (hasDigit ? 1 : 0) + (hasSymbol ? 1 : 0);
    score += variety * 7;
    if (variety >= 4) score += 2;
    if (length >= 8 && variety >= 3) score += 10;
    if (length >= 12 && variety >= 3) score += 5;
    if (uniquenessRatio > 0.85) score += 10;
    else if (uniquenessRatio > 0.7) score += 7;
    else if (uniquenessRatio > 0.5) score += 4;

    if (hasRepeat) score -= 8;
    if (hasSequence) score -= 10;
    if (isCommon) score -= 35;
    if (isSameChar) score -= 30;
    if (length < 6) score -= 10;
    if (hasSpace) score += 2;

    score = Math.max(0, Math.min(100, score));

    return {
      score: score,
      length: length,
      hasUpper: hasUpper,
      hasLower: hasLower,
      hasDigit: hasDigit,
      hasSymbol: hasSymbol,
      hasRepeat: hasRepeat,
      hasSequence: hasSequence,
      isCommon: isCommon,
      variety: variety
    };
  }

  function hasSequentialChars(str) {
    if (str.length < 4) return false;
    var lower = str.toLowerCase();
    var asc = 1, desc = 1;
    for (var i = 1; i < lower.length; i++) {
      var diff = lower.charCodeAt(i) - lower.charCodeAt(i - 1);
      if (diff === 1) { asc++; desc = 1; if (asc >= 4) return true; }
      else if (diff === -1) { desc++; asc = 1; if (desc >= 4) return true; }
      else { asc = 1; desc = 1; }
    }
    return false;
  }

  function isCommonPassword(str) {
    if (!str) return false;
    var lower = str.toLowerCase();
    for (var i = 0; i < COMMON.length; i++) {
      if (lower === COMMON[i]) return true;
      if (lower.length <= 10 && lower.indexOf(COMMON[i]) !== -1) return true;
    }
    return false;
  }

  function getStatus(score) {
    if (score >= 75) return {
      label: 'Strong Strength',
      color: '#22C55E',
      desc: 'Your password is strong and well protected against common attacks.'
    };
    if (score >= 42) return {
      label: 'Moderate Strength',
      color: '#F5B82E',
      desc: 'Your password is somewhat secure, but it can be stronger.'
    };
    return {
      label: 'Weak Strength',
      color: '#EF4444',
      desc: 'Your password is easy to guess. Add length and more character variety.'
    };
  }

  function getSuggestionItems(a) {
    return [
      { text: 'Good length (12+ characters)', pass: a.length >= 12 },
      { text: 'Upper & lowercase letters', pass: a.hasUpper && a.hasLower },
      { text: 'Numbers included', pass: a.hasDigit },
      { text: 'Symbols included', pass: a.hasSymbol },
      { text: 'Avoid repeated / sequential patterns', pass: !a.hasRepeat && !a.hasSequence },
      { text: 'Avoid common passwords', pass: !a.isCommon }
    ];
  }

  function render() {
    var password = passwordInput.value;
    var isEmpty = password.length === 0;
    var analysis = analyse(password);
    var status = isEmpty
      ? { label: 'Awaiting Input', color: '#A1A1BA', desc: 'Enter a password to see its strength.' }
      : getStatus(analysis.score);

    scorePercent.textContent = isEmpty ? '—' : analysis.score + '%';
    scorePercent.style.color = status.color;
    statusTitle.textContent = status.label;
    statusTitle.style.color = status.color;
    statusDesc.textContent = status.desc;

    var offset = isEmpty ? GAUGE_CIRCUMFERENCE : GAUGE_CIRCUMFERENCE * (1 - analysis.score / 100);
    gaugeValue.style.strokeDashoffset = offset.toFixed(2);
    gaugeValue.style.stroke = status.color;
    horizontalFill.style.width = isEmpty ? '0%' : analysis.score + '%';
    horizontalFill.style.background = status.color;
    horizontalFill.style.boxShadow = isEmpty ? 'none' : '0 0 12px ' + status.color + '80';

    var items = isEmpty ? getEmptySuggestionItems() : getSuggestionItems(analysis);
    suggestionList.innerHTML = '';
    items.forEach(function (item) {
      var li = document.createElement('li');
      li.className = 'suggestion ' + (isEmpty ? 'neutral' : (item.pass ? 'pass' : 'fail'));
      var mark = document.createElement('span');
      mark.className = 'mark';
      mark.innerHTML = isEmpty ? '&#8212;' : (item.pass ? '&#10004;' : '&#10008;');
      var text = document.createElement('span');
      text.textContent = item.text;
      li.appendChild(mark);
      li.appendChild(text);
      suggestionList.appendChild(li);
    });
  }

  function getEmptySuggestionItems() {
    return [
      { text: 'Good length (12+ characters)' },
      { text: 'Upper & lowercase letters' },
      { text: 'Numbers included' },
      { text: 'Symbols included' },
      { text: 'Avoid repeated / sequential patterns' },
      { text: 'Avoid common passwords' }
    ];
  }

  // ---------- Secure generation ----------
  function secureRandomInt(maxExclusive) {
    if (maxExclusive <= 0) return 0;
    var limit = Math.pow(2, 32);
    var threshold = limit - (limit % maxExclusive);
    var arr = new Uint32Array(1);
    do {
      crypto.getRandomValues(arr);
    } while (arr[0] >= threshold);
    return arr[0] % maxExclusive;
  }

  function pick(pool) { return pool.charAt(secureRandomInt(pool.length)); }

  function shuffle(array) {
    for (var i = array.length - 1; i > 0; i--) {
      var j = secureRandomInt(i + 1);
      var temp = array[i]; array[i] = array[j]; array[j] = temp;
    }
    return array;
  }

  function buildPool(useUpper, useLower, useDigits, useSymbols) {
    var pool = '';
    var sets = [];
    if (useLower) { pool += LOWER; sets.push(LOWER); }
    if (useUpper) { pool += UPPER; sets.push(UPPER); }
    if (useDigits) { pool += DIGITS; sets.push(DIGITS); }
    if (useSymbols) { pool += SYMBOLS; sets.push(SYMBOLS); }
    return { pool: pool, sets: sets };
  }

  function getPreferences() {
    return {
      length: Math.max(8, Math.min(64, parseInt(lengthRange.value, 10) || 16)),
      upper: optUpper.checked,
      lower: true,
      digits: optNumbers.checked,
      symbols: optSymbols.checked
    };
  }

  function generateStrongPassword() {
    var prefs = getPreferences();
    var built = buildPool(prefs.upper, prefs.lower, prefs.digits, prefs.symbols);
    if (!built.pool) {
      built = buildPool(true, true, true, true);
      prefs.upper = true; prefs.lower = true; prefs.digits = true; prefs.symbols = true;
    }

    var chars = [];

    // Guarantee at least one from each selected set.
    built.sets.forEach(function (set) { chars.push(pick(set)); });

    // Add a couple of extra symbols/digits for a clear strength bump.
    if (prefs.symbols) chars.push(pick(SYMBOLS));
    if (prefs.digits) chars.push(pick(DIGITS));
    if (prefs.upper) chars.push(pick(UPPER));

    while (chars.length < prefs.length) chars.push(pick(built.pool));
    if (chars.length > prefs.length) chars = chars.slice(0, prefs.length);

    // Reshuffle so guaranteed characters aren't predictable.
    shuffle(chars);

    // Final validation: regenerate if it somehow scores below 70.
    var candidate = chars.join('');
    var attempts = 0;
    while (analyse(candidate).score < 70 && attempts < 8) {
      shuffle(chars);
      candidate = chars.join('');
      attempts++;
    }

    lastSuggested = candidate;
    suggestedPassword.textContent = candidate;
    return candidate;
  }

  // ---------- UI wiring ----------
  passwordInput.addEventListener('input', render);

  toggleVisibility.addEventListener('click', function () {
    var showing = passwordInput.type === 'password';
    passwordInput.type = showing ? 'text' : 'password';
    toggleVisibility.classList.toggle('showing', showing);
    toggleVisibility.setAttribute('aria-pressed', showing ? 'true' : 'false');
    toggleVisibility.setAttribute('aria-label', showing ? 'Hide password' : 'Show password');
    passwordInput.focus();
  });

  generateBtn.addEventListener('click', function () {
    generateStrongPassword();
    showToast('New strong password generated');
  });

  settingsGenerate.addEventListener('click', function () {
    var generated = generateStrongPassword();
    settingsPreviewValue.textContent = generated;
    settingsPreview.hidden = false;
    showToast('New strong password generated');
  });

  lengthRange.addEventListener('input', function () {
    lengthValue.textContent = lengthRange.value;
  });

  copyBtn.addEventListener('click', function () {
    if (!lastSuggested) {
      generateStrongPassword();
    }
    var text = lastSuggested;
    var done = function () {
      copyBtn.classList.add('copied');
      showToast('Copied to clipboard');
      setTimeout(function () { copyBtn.classList.remove('copied'); }, 1600);
    };
    var fail = function () {
      showToast('Could not copy. Select and copy manually.');
    };

    if (navigator.clipboard && navigator.clipboard.writeText) {
      navigator.clipboard.writeText(text).then(done, function () {
        fallbackCopy(text) ? done() : fail();
      });
    } else {
      fallbackCopy(text) ? done() : fail();
    }
  });

  function fallbackCopy(text) {
    var ta = document.createElement('textarea');
    ta.value = text;
    ta.setAttribute('readonly', '');
    ta.style.position = 'fixed';
    ta.style.opacity = '0';
    document.body.appendChild(ta);
    ta.select();
    var ok = false;
    try { ok = document.execCommand('copy'); } catch (e) { ok = false; }
    document.body.removeChild(ta);
    return ok;
  }

  function showToast(message) {
    toast.textContent = message;
    toast.classList.add('show');
    if (toastTimer) clearTimeout(toastTimer);
    toastTimer = setTimeout(function () { toast.classList.remove('show'); }, 2000);
  }

  // ---------- Navigation & theme ----------
  function switchPage(page) {
    ['home', 'about', 'settings'].forEach(function (name) {
      var el = document.getElementById('page-' + name);
      if (el) {
        el.hidden = name !== page;
        el.classList.toggle('active', name === page);
      }
    });
    var navButtons = document.querySelectorAll('[data-page]');
    for (var i = 0; i < navButtons.length; i++) {
      navButtons[i].classList.toggle('active', navButtons[i].getAttribute('data-page') === page);
    }
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  var navButtons = document.querySelectorAll('[data-page]');
  for (var i = 0; i < navButtons.length; i++) {
    navButtons[i].addEventListener('click', function () {
      switchPage(this.getAttribute('data-page'));
    });
  }

  var mobileSettingsTop = document.getElementById('mobileSettingsTop');
  if (mobileSettingsTop) {
    mobileSettingsTop.addEventListener('click', function () { switchPage('settings'); });
  }

  var themeButtons = document.querySelectorAll('.theme-btn');
  for (var t = 0; t < themeButtons.length; t++) {
    themeButtons[t].addEventListener('click', function () {
      var theme = this.getAttribute('data-theme');
      setTheme(theme);
    });
  }

  function setTheme(theme) {
    document.body.classList.toggle('theme-light', theme === 'light');
    var buttons = document.querySelectorAll('.theme-btn');
    for (var i = 0; i < buttons.length; i++) {
      var active = buttons[i].getAttribute('data-theme') === theme;
      buttons[i].classList.toggle('active', active);
      buttons[i].setAttribute('aria-pressed', active ? 'true' : 'false');
    }
    try { localStorage.setItem('sguard-theme', theme); } catch (e) { /* ignore */ }
  }

  try {
    var savedTheme = localStorage.getItem('sguard-theme');
    if (savedTheme === 'light' || savedTheme === 'dark') setTheme(savedTheme);
  } catch (e) { /* ignore */ }

  // ---------- Init ----------
  render();
  generateStrongPassword();
})();
