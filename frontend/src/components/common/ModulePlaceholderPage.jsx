import PageHeader from './PageHeader';

export default function ModulePlaceholderPage({
  title,
  subtitle,
  owner,
  branch,
  tables,
}) {
  return (
    <section style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
      <PageHeader
        title={title}
        subtitle={subtitle}
        action={<span className="badge">{branch}</span>}
      />
      <div className="card">
        <p style={{ marginTop: 0 }}>
          <strong>Assigned Module Owner:</strong> {owner}
        </p>
        <p style={{ marginBottom: '0.5rem' }}>
          <strong>Approved Database Tables:</strong>
        </p>
        <ul style={{ margin: 0, paddingLeft: '1.25rem', color: 'var(--text-secondary)' }}>
          {tables.map((table) => (
            <li key={table}>{table}</li>
          ))}
        </ul>
      </div>
    </section>
  );
}

