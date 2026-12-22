import { money, shortDate } from '../utils/format';

// A list of expenses. The Edit and Delete buttons only show when those handlers are passed in.
export default function ExpenseList({ expenses, onEdit, onDelete }) {
    return (
        <ul className="rows">
            {expenses.map((e) => (
                <li key={e.id}>
                    <span className="dot" style={{ background: e.categoryColor }} />
                    <div className="what">
                        <strong>{e.description}</strong>
                        <span>{e.categoryName}, {shortDate(e.date)}</span>
                    </div>
                    <b>{money(e.amount)}</b>
                    {onEdit && (
                        <div className="row-actions">
                            <button type="button" className="link" onClick={() => onEdit(e)}>Edit</button>
                            <button type="button" className="link danger-text" onClick={() => onDelete(e)}>Delete</button>
                        </div>
                    )}
                </li>
            ))}
        </ul>
    );
}
