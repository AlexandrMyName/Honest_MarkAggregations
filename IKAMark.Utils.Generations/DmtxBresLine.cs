 

using System;

namespace DataMatrixGenerator.NetCore;

internal struct DmtxBresLine
{
    private int _xStep;

    private int _yStep;

    private int _xDelta;

    private int _yDelta;

    private bool _steep;

    private int _xOut;

    private int _yOut;

    private int _travel;

    private int _outward;

    private int _error;

    private DmtxPixelLoc _loc;

    private DmtxPixelLoc _loc0;

    private DmtxPixelLoc _loc1;

    internal int XStep
    {
        get
        {
            return _xStep;
        }
        set
        {
            _xStep = value;
        }
    }

    internal int YStep
    {
        get
        {
            return _yStep;
        }
        set
        {
            _yStep = value;
        }
    }

    internal int XDelta
    {
        get
        {
            return _xDelta;
        }
        set
        {
            _xDelta = value;
        }
    }

    internal int YDelta
    {
        get
        {
            return _yDelta;
        }
        set
        {
            _yDelta = value;
        }
    }

    internal bool Steep
    {
        get
        {
            return _steep;
        }
        set
        {
            _steep = value;
        }
    }

    internal int XOut
    {
        get
        {
            return _xOut;
        }
        set
        {
            _xOut = value;
        }
    }

    internal int YOut
    {
        get
        {
            return _yOut;
        }
        set
        {
            _yOut = value;
        }
    }

    internal int Travel
    {
        get
        {
            return _travel;
        }
        set
        {
            _travel = value;
        }
    }

    internal int Outward
    {
        get
        {
            return _outward;
        }
        set
        {
            _outward = value;
        }
    }

    internal int Error
    {
        get
        {
            return _error;
        }
        set
        {
            _error = value;
        }
    }

    internal DmtxPixelLoc Loc
    {
        get
        {
            return _loc;
        }
        set
        {
            _loc = value;
        }
    }

    internal DmtxPixelLoc Loc0
    {
        get
        {
            return _loc0;
        }
        set
        {
            _loc0 = value;
        }
    }

    internal DmtxPixelLoc Loc1
    {
        get
        {
            return _loc1;
        }
        set
        {
            _loc1 = value;
        }
    }

    internal DmtxBresLine(DmtxBresLine orig)
    {
        _error = orig._error;
        _loc = new DmtxPixelLoc
        {
            X = orig._loc.X,
            Y = orig._loc.Y
        };
        _loc0 = new DmtxPixelLoc
        {
            X = orig._loc0.X,
            Y = orig._loc0.Y
        };
        _loc1 = new DmtxPixelLoc
        {
            X = orig._loc1.X,
            Y = orig._loc1.Y
        };
        _outward = orig._outward;
        _steep = orig._steep;
        _travel = orig._travel;
        _xDelta = orig._xDelta;
        _xOut = orig._xOut;
        _xStep = orig._xStep;
        _yDelta = orig._yDelta;
        _yOut = orig._yOut;
        _yStep = orig._yStep;
    }

    internal DmtxBresLine(DmtxPixelLoc loc0, DmtxPixelLoc loc1, DmtxPixelLoc locInside)
    {
        _loc0 = loc0;
        _loc1 = loc1;
        _xStep = ((loc0.X < loc1.X) ? 1 : (-1));
        _yStep = ((loc0.Y < loc1.Y) ? 1 : (-1));
        _xDelta = Math.Abs(loc1.X - loc0.X);
        _yDelta = Math.Abs(loc1.Y - loc0.Y);
        _steep = _yDelta > _xDelta;
        if (_steep)
        {
            DmtxPixelLoc dmtxPixelLoc;
            DmtxPixelLoc dmtxPixelLoc2;
            if (loc0.Y < loc1.Y)
            {
                dmtxPixelLoc = loc0;
                dmtxPixelLoc2 = loc1;
            }
            else
            {
                dmtxPixelLoc = loc1;
                dmtxPixelLoc2 = loc0;
            }

            int num = (dmtxPixelLoc2.X - dmtxPixelLoc.X) * (locInside.Y - dmtxPixelLoc2.Y) - (dmtxPixelLoc2.Y - dmtxPixelLoc.Y) * (locInside.X - dmtxPixelLoc2.X);
            _xOut = ((num > 0) ? 1 : (-1));
            _yOut = 0;
        }
        else
        {
            DmtxPixelLoc dmtxPixelLoc;
            DmtxPixelLoc dmtxPixelLoc2;
            if (loc0.X > loc1.X)
            {
                dmtxPixelLoc = loc0;
                dmtxPixelLoc2 = loc1;
            }
            else
            {
                dmtxPixelLoc = loc1;
                dmtxPixelLoc2 = loc0;
            }

            int num = (dmtxPixelLoc2.X - dmtxPixelLoc.X) * (locInside.Y - dmtxPixelLoc2.Y) - (dmtxPixelLoc2.Y - dmtxPixelLoc.Y) * (locInside.X - dmtxPixelLoc2.X);
            _xOut = 0;
            _yOut = ((num > 0) ? 1 : (-1));
        }

        _loc = loc0;
        _travel = 0;
        _outward = 0;
        _error = (_steep ? (_yDelta / 2) : (_xDelta / 2));
    }

    internal bool GetStep(DmtxPixelLoc target, ref int travel, ref int outward)
    {
        if (_steep)
        {
            travel = ((_yStep > 0) ? (target.Y - _loc.Y) : (_loc.Y - target.Y));
            Step(travel, 0);
            outward = ((_xOut > 0) ? (target.X - _loc.X) : (_loc.X - target.X));
            if (_yOut != 0)
            {
                throw new Exception("Invald yOut value for bresline step!");
            }
        }
        else
        {
            travel = ((_xStep > 0) ? (target.X - _loc.X) : (_loc.X - target.X));
            Step(travel, 0);
            outward = ((_yOut > 0) ? (target.Y - _loc.Y) : (_loc.Y - target.Y));
            if (_xOut != 0)
            {
                throw new Exception("Invald xOut value for bresline step!");
            }
        }

        return true;
    }

    internal bool Step(int travel, int outward)
    {
        if (Math.Abs(travel) >= 2)
        {
            throw new ArgumentException("Invalid value for 'travel' in BaseLineStep!");
        }

        if (travel > 0)
        {
            _travel++;
            if (_steep)
            {
                _loc = new DmtxPixelLoc
                {
                    X = _loc.X,
                    Y = _loc.Y + _yStep
                };
                _error -= _xDelta;
                if (_error < 0)
                {
                    _loc = new DmtxPixelLoc
                    {
                        X = _loc.X + _xStep,
                        Y = _loc.Y
                    };
                    _error += _yDelta;
                }
            }
            else
            {
                _loc = new DmtxPixelLoc
                {
                    X = _loc.X + _xStep,
                    Y = _loc.Y
                };
                _error -= _yDelta;
                if (_error < 0)
                {
                    _loc = new DmtxPixelLoc
                    {
                        X = _loc.X,
                        Y = _loc.Y + _yStep
                    };
                    _error += _xDelta;
                }
            }
        }
        else if (travel < 0)
        {
            _travel--;
            if (_steep)
            {
                _loc = new DmtxPixelLoc
                {
                    X = _loc.X,
                    Y = _loc.Y - _yStep
                };
                _error += _xDelta;
                if (Error >= YDelta)
                {
                    _loc = new DmtxPixelLoc
                    {
                        X = _loc.X - _xStep,
                        Y = _loc.Y
                    };
                    _error -= _yDelta;
                }
            }
            else
            {
                _loc = new DmtxPixelLoc
                {
                    X = _loc.X - _xStep,
                    Y = _loc.Y
                };
                _error += _yDelta;
                if (_error >= _xDelta)
                {
                    _loc = new DmtxPixelLoc
                    {
                        X = _loc.X,
                        Y = _loc.Y - _yStep
                    };
                    _error -= _xDelta;
                }
            }
        }

        for (int i = 0; i < outward; i++)
        {
            _outward++;
            _loc = new DmtxPixelLoc
            {
                X = _loc.X + _xOut,
                Y = _loc.Y + _yOut
            };
        }

        return true;
    }
} 