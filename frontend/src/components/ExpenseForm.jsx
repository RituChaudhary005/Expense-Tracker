import { useState } from 'react';
import { errorMessage, saveExpense } from '../services/api';
import { today } from '../utils/format';
import Field from './Field';

// Used for both "add" (expense is null) and "edit" (expense is the row being changed).
export default function ExpenseForm({ expense, categories, defaultDate, onSaved, onCancel }) {
    const [amount, setAmount] = useState(expense?.amount ?? '');
    const [description, setDescription] = useState(expense?.description ?? '');
    const [categoryId, setCategoryId] = useState(expense?.categoryId ?? '');
    const [date, setDate] = useState(expense?.date ?? defaultDate);
    const [errors, setErrors] = useState({});
    const [serverError, setServerError] = useState('');

    // Check the form in the browser first, so mistakes are caught before any request is sent.
    function validate() {
        const found = {};
        if ((Number(amount) <= 0)) found.amount = 'Enter an amount above zero.';
        if (!description.trim()) found.description = 'Say what you spent on.';
        if (!categoryId) found.categoryId = 'Choose a category.';
        if (!date) found.date = 'Pick a date.';
        return found;
    }

    async function submit(event) {
        event.preventDefault();
        const found = validate();
        setErrors(found);
        if (Object.keys(found).length > 0) return;

        try {
            await saveExpense({ id: expense?.id, amount: Number(amount), description, categoryId, date });
            onSaved(); // the page reloads its list
        } catch (e) {
            setServerError(errorMessage(e));
        }
    }

    return (
        <form className="panel form" onSubmit={submit} noValidate>
            <h2>{expense ? 'Edit expense' : 'Add expense'}</h2>
            <Field label="Amount (₹)" error={errors.amount}>
                <input className="amount-input" type="number" step="0.01" min="0" autoFocus
                    value={amount} onChange={(e) => setAmount(e.target.value)} />
            </Field>
            <Field label="What was it for?" error={errors.description}>
                <input maxLength="100" value={description} onChange={(e) => setDescription(e.target.value)} />
            </Field>
            <div className="chips">
                <p>Category</p>
                {categories.map((c) => (
                    <button key={c.id} type="button" aria-pressed={categoryId === c.id}
                        className={categoryId === c.id ? 'chip on' : 'chip'}
                        style={{ '--c': c.color }} onClick={() => setCategoryId(c.id)}>
                        {c.name}
                    </button>
                ))}
                {errors.categoryId && <em role="alert">{errors.categoryId}</em>}
            </div>
            <Field label="Date" error={errors.date}>
                <input type="date" max={today()} value={date} onChange={(e) => setDate(e.target.value)} />
            </Field>
            {serverError && <p className="form-error" role="alert">{serverError}</p>}
            <div className="form-actions">
                <button type="button" className="button quiet" onClick={onCancel}>Cancel</button>
                <button className="button">{expense ? 'Save changes' : 'Add expense'}</button>
            </div>
        </form>
    );
}
