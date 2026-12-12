import express from 'express';
import helmet from 'helmet';
import { livenessCheck } from './controllers/healthController';
import { errorHandler } from './middleware/errorHandler';
import { requireServiceAuth } from './middleware/serviceAuth';
import internalRouter from './routes';

export function createApp() {
  const app = express();

  app.use(helmet());
  app.use(express.json({ limit: '1mb' }));

  // Lightweight liveness endpoint (exposes no database details or secrets)
  app.get('/health', livenessCheck);

  // All data-access endpoints require service-to-service authentication
  app.use('/internal', requireServiceAuth, internalRouter);

  app.use((_req, res) => {
    res.status(404).json({
      success: false,
      message: 'Internal endpoint not found.',
      errors: [],
    });
  });

  app.use(errorHandler);

  return app;
}

