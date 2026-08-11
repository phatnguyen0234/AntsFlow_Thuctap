import type {
  LevelValidationResult,
} from "../validation/level-validator";

interface LevelValidationPanelProps {
  result: LevelValidationResult;
}

export function LevelValidationPanel({
  result,
}: LevelValidationPanelProps) {
  return (
    <section
      className={
        result.isValid
          ? "level-validation valid"
          : "level-validation invalid"
      }
    >
      <header className="level-validation-header">
        <h2>Full Level Validation</h2>

        <strong>
          {result.isValid
            ? "VALID"
            : `${result.errors.length} ERROR`}
        </strong>
      </header>

      {result.errors.length > 0 && (
        <div className="validation-errors">
          <h3>Errors</h3>

          <ul>
            {result.errors.map(
              (error, index) => (
                <li
                  key={
                    `${error.code}-` +
                    `${error.path}-` +
                    `${index}`
                  }
                >
                  <strong>
                    {error.code}
                  </strong>

                  {" — "}

                  <code>
                    {error.path}
                  </code>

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
                    `${warning.code}-` +
                    `${warning.path}-` +
                    `${index}`
                  }
                >
                  <strong>
                    {warning.code}
                  </strong>

                  {" — "}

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