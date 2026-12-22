import { Link } from 'react-router-dom';
import ExpenseList from '../components/ExpenseList';
import MonthPicker from '../components/MonthPicker';
import useFetch from '../hooks/useFetch';
import useMonth from '../hooks/useMonth';
import { getExpenses, getSummary } from '../services/api';
import { money, monthName } from '../utils/format';

export default function DashboardPage() {
    const { year, month, move } = useMonth();
    const { data, error, loading, reload } = useFetch(
        () => Promise.all([getSummary(year, month), getExpenses(year, month)]),
        [year, month],
    );

    return (
        <>
            <header className="page-header">
                <h1>Overview</h1>
                <div className="header-actions">
                    <MonthPicker year={year} month={month} move={move} />
                    <Link to="/expenses" className="button">+ Add expense</Link>
                </div>
            </header>

            {error && (
                <div className="status" role="alert">
                    <p>{error}</p>
                    <button type="button" className="button" onClick={reload}>Try again</button>
                </div>
            )}
            {!data && loading && <p className="status">Loading…</p>}

            {data && <Summary summary={data[0]} expenses={data[1]} year={year} month={month} />}
        </>
    );
}

function Summary({ summary, expenses, year, month }) {
    const { total, categories } = summary;

    return (
        <>
            <section className="hero">
                <p>Spent in {monthName(year, month)}</p>
                <p className="big">{money(total)}</p>

                {/* One bar: each coloured block is a category, sized by its share of the total. */}
                <div className="strip">
                    {categories.map((c) => (
                        <span key={c.categoryId} title={`${c.name}: ${money(c.total)}`}
                            style={{ width: `${(c.total / total) * 100}%`, background: c.color }} />
                    ))}
                </div>
                {categories.length === 0 && <p>Nothing spent this month. Add an expense to fill the bar.</p>}
            </section>

            <div className="grid">
                <section className="panel">
                    <h2>By category</h2>
                    <ul className="breakdown">
                        {categories.map((c) => (
                            <li key={c.categoryId} style={{ '--c': c.color }}>
                                <p>
                                    <strong>{c.name}</strong>
                                    <span>{money(c.total)} ({Math.round((c.total / total) * 100)}%)</span>
                                </p>
                                <div className="meter"><span style={{ width: `${(c.total / total) * 100}%` }} /></div>
                            </li>
                        ))}
                    </ul>
                    {categories.length === 0 && <p className="empty">No spending yet.</p>}
                </section>

                <section className="panel">
                    <div className="panel-head">
                        <h2>Recent expenses</h2>
                        <Link to="/expenses">See all</Link>
                    </div>
                    {expenses.length > 0
                        ? <ExpenseList expenses={expenses.slice(0, 5)} />
                        : <p className="empty">No expenses this month.</p>}
                </section>
            </div>
        </>
    );
}
