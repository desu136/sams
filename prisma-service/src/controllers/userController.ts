import { NextFunction, Request, Response } from 'express';
import { findUserForAuthByEmail } from '../services/userService';

export async function getUserForAuthByEmail(
  req: Request,
  res: Response,
  next: NextFunction,
): Promise<void> {
  try {
    const { email } = req.body as { email: string };
    const user = await findUserForAuthByEmail(email);
    res.status(200).json({
      success: true,
      message: 'User record retrieved for authentication.',
      data: user,
    });
  } catch (error) {
    next(error);
  }
}

