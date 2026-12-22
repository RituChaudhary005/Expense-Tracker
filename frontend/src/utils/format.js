const rupees = new Intl.NumberFormat('en-IN', { style: 'currency', currency: 'INR', minimumFractionDigits: 0, maximumFractionDigits: 2 });

export const money = (value) => rupees.format(value);

export const monthName = (year, month) =>
    new Date(year, month - 1, 1).toLocaleDateString('en-IN', { month: 'long' });

export const monthTitle = (year, month) => `${monthName(year, month)} ${year}`;

// "2026-12-05" -> "5 Dec". The time is added so the date is not shifted by time zones.
export const shortDate = (isoDate) =>
    new Date(`${isoDate}T00:00:00`).toLocaleDateString('en-IN', { day: 'numeric', month: 'short' });

// Today as "2026-12-15", built from local parts (toISOString would use UTC).
export function today() {
    const d = new Date();
    const pad = (n) => String(n).padStart(2, '0');
    return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
}

