import type { Payslip } from '../../types/api';
import { formatMoney, formatMonth, formatPercent, rangeLabel } from '../../utils/format';

export function PayslipView({ payslip }: { payslip: Payslip }) {
  return (
    <article className="payslip">
      <header className="payslip-header">
        <div>
          <p className="eyebrow">Payslip · {formatMonth(payslip.payrollMonth)}</p>
          <h2>{payslip.employeeName}</h2>
          <p className="muted">
            {payslip.department} · Employee #{payslip.employeeId}
          </p>
        </div>
        <div className="payslip-net">
          <span>Net salary</span>
          <strong>{formatMoney(payslip.netSalary)}</strong>
        </div>
      </header>

      <section className="summary-grid" aria-label="Payslip summary">
        <div className="summary-card">
          <span>Gross salary</span>
          <strong>{formatMoney(payslip.grossSalary)}</strong>
        </div>
        <div className="summary-card">
          <span>Total allowances</span>
          <strong>{formatMoney(payslip.totalAllowances)}</strong>
        </div>
        <div className="summary-card">
          <span>Income tax</span>
          <strong>{formatMoney(payslip.totalIncomeTax)}</strong>
        </div>
        <div className="summary-card">
          <span>Social insurance</span>
          <strong>{formatMoney(payslip.socialInsurance)}</strong>
        </div>
        <div className="summary-card">
          <span>Other deductions</span>
          <strong>{formatMoney(payslip.totalOtherDeductions)}</strong>
        </div>
        <div className="summary-card summary-card-accent">
          <span>Net salary</span>
          <strong>{formatMoney(payslip.netSalary)}</strong>
        </div>
      </section>

      <div className="payslip-columns">
        <section className="panel">
          <h3>Earnings</h3>
          <dl className="line-items">
            <div>
              <dt>Base salary</dt>
              <dd>{formatMoney(payslip.baseSalary)}</dd>
            </div>
            {payslip.allowances.map((allowance) => (
              <div key={allowance.code}>
                <dt>
                  {allowance.description}
                  <span className="code-tag">{allowance.code}</span>
                </dt>
                <dd>{formatMoney(allowance.amount)}</dd>
              </div>
            ))}
            <div className="line-total">
              <dt>Total allowances</dt>
              <dd>{formatMoney(payslip.totalAllowances)}</dd>
            </div>
            <div className="line-total line-strong">
              <dt>Gross salary</dt>
              <dd>{formatMoney(payslip.grossSalary)}</dd>
            </div>
          </dl>
        </section>

        <section className="panel">
          <h3>Deductions</h3>
          <dl className="line-items">
            <div>
              <dt>Income tax</dt>
              <dd>{formatMoney(payslip.totalIncomeTax)}</dd>
            </div>
            <div>
              <dt>Social insurance</dt>
              <dd>{formatMoney(payslip.socialInsurance)}</dd>
            </div>
            {payslip.otherDeductions.map((deduction) => (
              <div key={deduction.code}>
                <dt>
                  {deduction.description}
                  <span className="code-tag">{deduction.code}</span>
                </dt>
                <dd>{formatMoney(deduction.amount)}</dd>
              </div>
            ))}
            <div className="line-total">
              <dt>Total other deductions</dt>
              <dd>{formatMoney(payslip.totalOtherDeductions)}</dd>
            </div>
            <div className="line-total line-strong">
              <dt>Net salary</dt>
              <dd>{formatMoney(payslip.netSalary)}</dd>
            </div>
          </dl>
        </section>
      </div>

      <section className="panel">
        <h3>Progressive income tax</h3>
        <p className="panel-note">
          Taxable income is {formatMoney(payslip.taxableIncome)}. Each rate applies only to the
          portion of income that falls inside its bracket.
        </p>

        <div className="table-wrapper">
          <table className="data-table data-table-compact">
            <thead>
              <tr>
                <th scope="col">Bracket</th>
                <th scope="col" className="align-right">Rate</th>
                <th scope="col" className="align-right">Taxable amount</th>
                <th scope="col" className="align-right">Tax</th>
              </tr>
            </thead>
            <tbody>
              {payslip.taxBreakdown.map((bracket) => (
                <tr key={bracket.label}>
                  <td>{rangeLabel(bracket.fromAmount, bracket.toAmount)}</td>
                  <td className="align-right tabular">{formatPercent(bracket.rate)}</td>
                  <td className="align-right tabular">{formatMoney(bracket.taxableAmount)}</td>
                  <td className="align-right tabular">{formatMoney(bracket.taxAmount)}</td>
                </tr>
              ))}
            </tbody>
            <tfoot>
              <tr>
                <th scope="row" colSpan={3}>Total income tax</th>
                <td className="align-right tabular">{formatMoney(payslip.totalIncomeTax)}</td>
              </tr>
            </tfoot>
          </table>
        </div>
      </section>

      <section className="panel">
        <h3>Social insurance</h3>
        <dl className="line-items">
          <div>
            <dt>Rate</dt>
            <dd>{formatPercent(payslip.insuranceRate)}</dd>
          </div>
          <div>
            <dt>Calculation basis (base salary)</dt>
            <dd>{formatMoney(payslip.insuranceBasis)}</dd>
          </div>
          <div>
            <dt>Monthly cap</dt>
            <dd>
              {payslip.insuranceCap === null ? (
                'No cap configured'
              ) : (
                <>
                  {formatMoney(payslip.insuranceCap)}
                  {payslip.insuranceCapReached ? (
                    <span className="badge badge-warning">Cap reached</span>
                  ) : null}
                </>
              )}
            </dd>
          </div>
          <div className="line-total line-strong">
            <dt>Contribution</dt>
            <dd>{formatMoney(payslip.socialInsurance)}</dd>
          </div>
        </dl>
      </section>

      <footer className="payslip-footer">
        All amounts are calculated by the backend and rounded to two decimals using
        half-away-from-zero rounding. Net salary reconciles exactly with the components shown above.
      </footer>
    </article>
  );
}
