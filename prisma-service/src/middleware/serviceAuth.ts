import crypto from 'crypto';
import { NextFunction, Request, Response } from 'express';
import { env } from '../config/env';
import { AppError } from '../utils/errors';

function hashSecret(value: string): Buffer {
  return crypto.createHash('sha256').update(value, 'utf8').digest();
}

/**
 * Verifies the shared internal service-to-service credential using
 * constant-time comparison over SHA-256 digests.
 */
export function requireServiceAuth(req: Request, _res: Response, next: NextFunction): void {
  const providedKey = req.header('X-Service-Key');

  if (!providedKey) {
    return next(new AppError('Missing internal service authentication header.', 401));
  }

  const expectedDigest = hashSecret(env.SERVICE_AUTH_SECRET);
  const providedDigest = hashSecret(providedKey);

  if (!crypto.timingSafeEqual(expectedDigest, providedDigest)) {
    return next(new AppError('Invalid internal service credential.', 403));
  }

  next();
}

