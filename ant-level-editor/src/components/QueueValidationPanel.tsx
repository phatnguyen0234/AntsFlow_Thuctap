import type {
  QueueValidationResult,
} from "../validation/queue-validator";

interface QueueValidationPanelProps {
  result: QueueValidationResult;
}

function formatDifference(
  difference: number
): string {
  if (difference > 0) {
    return `+${difference}`;
  }

  return `${difference}`;
}

export function QueueValidationPanel({
  result,
}: QueueValidationPanelProps) {
  return (
    <section
      className={
        result.isValid
          ? "queue-validation valid"
          : "queue-validation invalid"
      }
    >
      <header className="validation-header">
        <h2>Queue Validation</h2>

        <strong>
          {result.isValid
            ? "VALID"
            : `${result.errors.length} ERROR`}
        </strong>
      </header>

      <div className="balance-table-scroll">
        <table className="balance-table">
          <thead>
            <tr>
              <th>Color</th>
              <th>Map blocks</th>
              <th>Queue ants</th>
              <th>Difference</th>
            </tr>
          </thead>

          <tbody>
            {result.balances.map(
              balance => (
                <tr
                  key={balance.color}
                  className={
                    balance.isBalanced
                      ? "balance-ok"
                      : "balance-error"
                  }
                >
                  <td>
                    <span
                      className="balance-swatch"
                      style={{
                        backgroundColor:
                          balance.hex,
                      }}
                    />

                    {balance.color}
                  </td>

                  <td>
                    {balance.blockCount}
                  </td>

                  <td>
                    {balance.antCount}
                  </td>

                  <td>
                    {formatDifference(
                      balance.difference
                    )}
                  </td>
                </tr>
              )
            )}
          </tbody>
        </table>
      </div>

      {result.errors.length > 0 && (
        <div className="validation-errors">
          <h3>Errors</h3>

          <ul>
            {result.errors.map(
              (error, index) => (
                <li
                  key={
                    `${error.code}-${index}`
                  }
                >
                  <strong>
                    {error.code}
                  </strong>

                  {": "}
                  {error.message}
                </li>
              )
            )}
          </ul>
        </div>
      )}

      {result.warnings.length > 0 && (
        <div className="validation-warnings">
          <h3>Warnings</h3>

          <ul>
            {result.warnings.map(
              (warning, index) => (
                <li
                  key={
                    `${warning.code}-${index}`
                  }
                >
                  {warning.message}
                </li>
              )
            )}
          </ul>
        </div>
      )}
    </section>
  );
}