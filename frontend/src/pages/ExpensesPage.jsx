import { useState } from 'react';
import ExpenseForm from '../components/ExpenseForm';
import ExpenseList from '../components/ExpenseList';
import MonthPicker from '../components/MonthPicker';
import useFetch from '../hooks/useFetch';
import useMonth from '../hooks/useMonth';
import { deleteExpense, errorMessage, getCategories, getExpenses } from '../services/api';
import { money, today } from '../utils/format';

export default function ExpensesPage() {
    const { year, month, move } = useMonth();
    const [editing, setEditing] = useState(null); // null = form hidden, {} = adding, expense = editing
    const [search, setSearch] = useState('');
    const [categoryId, setCategoryId] = useState('');
    const [deleteError, setDeleteError] = useState('');

    const categories = useFetch(getCategories, []);
    const expenses = useFetch(() => getExpenses(year, month), [year, month]);

    // Searching and filtering happen in the browser on the list we already have.
    const visible = (expenses.data ?? []).filter(
        (e) =>
            (!categoryId || e.categoryId === Number(categoryId)) &&
            e.description.toLowerCase().includes(search.toLowerCase()),
    );
    const total = visible.reduce((sum, e) => sum + e.amount, 0);

    // New expenses start on today, or on the 1st when viewing another month.
    const defaultDate = today().startsWith(`${year}-${String(month).padStart(2, '0')}`)
        ? today()
        : `${year}-${String(month).padStart(2, '0')}-01`;

    async function remove(expense) {
        if (!window.confirm(`Delete "${expense.description}" (${money(expense.amount)})?`)) return;
        try {
            await deleteExpense(expense.id);
            expenses.reload();
        } catch (e) {
            setDeleteError(errorMessage(e));
        }
    }

    function saved() {
        setEditing(null);
        expenses.reload();
    }

    return (
        <>
            <header className="page-header">
                <h1>Expenses</h1>
                <div className="header-actions">
                    <MonthPicker year={year} month={month} move={move} />
                    <button type="button" className="button" onClick={() => setEditing({})} disabled={!categories.data}>
                        + Add expense
                    </button>
                </div>
            </header>

            {editing && categories.data && (
                <ExpenseForm
                    key={editing.id ?? 'new'}
                    expense={editing.id ? editing : null}
                    categories={categories.data}
                    defaultDate={defaultDate}
                    onSaved={saved}
                    onCancel={() => setEditing(null)}
                />
            )}

            <div className="filters">
                <input type="search" placeholder="Search expenses" aria-label="Search expenses"
                    value={search} onChange={(e) => setSearch(e.target.value)} />
                <select aria-label="Filter by category" value={categoryId} onChange={(e) => setCategoryId(e.target.value)}>
                    <option value="">All categories</option>
                    {categories.data?.map((c) => <option key={c.id} value={c.id}>{c.name}</option>)}
                </select>
                <p>{visible.length} expenses, <b>{money(total)}</b></p>
            </div>

            {deleteError && <p className="form-error" role="alert">{deleteError}</p>}

            <section className="panel">
                {expenses.error && (
                    <div className="status" role="alert">
                        <p>{expenses.error}</p>
                        <button type="button" className="button" onClick={expenses.reload}>Try again</button>
                    </div>
                )}
                {!expenses.data && expenses.loading && <p className="status">Loading…</p>}
                {expenses.data && visible.length > 0 && (
                    <ExpenseList expenses={visible} onEdit={setEditing} onDelete={remove} />
                )}
                {expenses.data && visible.length === 0 && (
                    <p className="empty">
                        {expenses.data.length > 0
                            ? 'No expenses match. Clear the search or pick all categories.'
                            : 'No expenses this month. Use “Add expense” to record one.'}
                    </p>
                )}
            </section>
        </>
    );
}
