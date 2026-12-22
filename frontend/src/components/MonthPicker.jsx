import { monthTitle } from '../utils/format';

export default function MonthPicker({ year, month, move }) {
    return (
        <div className="month-picker">
            <button type="button" onClick={() => move(-1)} aria-label="Previous month">‹</button>
            <span>{monthTitle(year, month)}</span>
            <button type="button" onClick={() => move(1)} aria-label="Next month">›</button>
        </div>
    );
}
