 

using System;

namespace DataMatrixGenerator.NetCore;

internal struct DmtxScanGrid
{
    private int _minExtent;

    private int _maxExtent;

    private int _xOffset;

    private int _yOffset;

    private int _xMin;

    private int _xMax;

    private int _yMin;

    private int _yMax;

    private int _total;

    private int _extent;

    private int _jumpSize;

    private int _pixelTotal;

    private int _startPos;

    private int _pixelCount;

    private int _xCenter;

    private int _yCenter;

    internal int MinExtent
    {
        get
        {
            return _minExtent;
        }
        set
        {
            _minExtent = value;
        }
    }

    internal int MaxExtent
    {
        get
        {
            return _maxExtent;
        }
        set
        {
            _maxExtent = value;
        }
    }

    internal int XOffset
    {
        get
        {
            return _xOffset;
        }
        set
        {
            _xOffset = value;
        }
    }

    internal int YOffset
    {
        get
        {
            return _yOffset;
        }
        set
        {
            _yOffset = value;
        }
    }

    internal int XMin
    {
        get
        {
            return _xMin;
        }
        set
        {
            _xMin = value;
        }
    }

    internal int XMax
    {
        get
        {
            return _xMax;
        }
        set
        {
            _xMax = value;
        }
    }

    internal int YMin
    {
        get
        {
            return _yMin;
        }
        set
        {
            _yMin = value;
        }
    }

    internal int YMax
    {
        get
        {
            return _yMax;
        }
        set
        {
            _yMax = value;
        }
    }

    internal int Total
    {
        get
        {
            return _total;
        }
        set
        {
            _total = value;
        }
    }

    internal int Extent
    {
        get
        {
            return _extent;
        }
        set
        {
            _extent = value;
        }
    }

    internal int JumpSize
    {
        get
        {
            return _jumpSize;
        }
        set
        {
            _jumpSize = value;
        }
    }

    internal int PixelTotal
    {
        get
        {
            return _pixelTotal;
        }
        set
        {
            _pixelTotal = value;
        }
    }

    internal int StartPos
    {
        get
        {
            return _startPos;
        }
        set
        {
            _startPos = value;
        }
    }

    internal int PixelCount
    {
        get
        {
            return _pixelCount;
        }
        set
        {
            _pixelCount = value;
        }
    }

    internal int XCenter
    {
        get
        {
            return _xCenter;
        }
        set
        {
            _xCenter = value;
        }
    }

    internal int YCenter
    {
        get
        {
            return _yCenter;
        }
        set
        {
            _yCenter = value;
        }
    }

    internal DmtxScanGrid(DmtxDecode dec)
    {
        int scanGap = dec.ScanGap;
        _xMin = dec.XMin;
        _xMax = dec.XMax;
        _yMin = dec.YMin;
        _yMax = dec.YMax;
        int num = _xMax - _xMin;
        int num2 = _yMax - _yMin;
        int num3 = ((num > num2) ? num : num2);
        if (num3 < 1)
        {
            throw new ArgumentException("Invalid max extent for Scan Grid: Must be greater than 0");
        }

        int num4;
        for (num4 = (_minExtent = 1); num4 < num3; num4 = (num4 + 1) * 2 - 1)
        {
            if (num4 <= scanGap)
            {
                _minExtent = num4;
            }
        }

        _maxExtent = num4;
        _xOffset = (_xMin + _xMax - _maxExtent) / 2;
        _yOffset = (_yMin + _yMax - _maxExtent) / 2;
        _total = 1;
        _extent = _maxExtent;
        _jumpSize = _extent + 1;
        _pixelTotal = 2 * _extent - 1;
        _startPos = _extent / 2;
        _pixelCount = 0;
        _xCenter = (_yCenter = _startPos);
        SetDerivedFields();
    }

    internal DmtxRange PopGridLocation(ref DmtxPixelLoc loc)
    {
        DmtxRange gridCoordinates;
        do
        {
            gridCoordinates = GetGridCoordinates(ref loc);
            _pixelCount++;
        }
        while (gridCoordinates == DmtxRange.DmtxRangeBad);
        return gridCoordinates;
    }

    private DmtxRange GetGridCoordinates(ref DmtxPixelLoc locRef)
    {
        if (_pixelCount >= _pixelTotal)
        {
            _pixelCount = 0;
            _xCenter += _jumpSize;
        }

        if (_xCenter > _maxExtent)
        {
            _xCenter = _startPos;
            _yCenter += _jumpSize;
        }

        if (_yCenter > _maxExtent)
        {
            _total *= 4;
            _extent /= 2;
            SetDerivedFields();
        }

        if (_extent == 0 || _extent < _minExtent)
        {
            int x = (locRef.Y = -1);
            locRef.X = x;
            return DmtxRange.DmtxRangeEnd;
        }

        int pixelCount = _pixelCount;
        if (pixelCount >= _pixelTotal)
        {
            throw new Exception("Scangrid is beyong image limits!");
        }

        DmtxPixelLoc dmtxPixelLoc = default(DmtxPixelLoc);
        if (pixelCount == _pixelTotal - 1)
        {
            dmtxPixelLoc.X = _xCenter;
            dmtxPixelLoc.Y = _yCenter;
        }
        else
        {
            int num2 = _pixelTotal / 2;
            int num3 = num2 / 2;
            if (pixelCount < num2)
            {
                dmtxPixelLoc.X = _xCenter + ((pixelCount < num3) ? (pixelCount - num3) : (num2 - pixelCount));
                dmtxPixelLoc.Y = _yCenter;
            }
            else
            {
                pixelCount -= num2;
                dmtxPixelLoc.X = _xCenter;
                dmtxPixelLoc.Y = _yCenter + ((pixelCount < num3) ? (pixelCount - num3) : (num2 - pixelCount));
            }
        }

        dmtxPixelLoc.X += _xOffset;
        dmtxPixelLoc.Y += _yOffset;
        locRef.X = dmtxPixelLoc.X;
        locRef.Y = dmtxPixelLoc.Y;
        if (dmtxPixelLoc.X < _xMin || dmtxPixelLoc.X > _xMax || dmtxPixelLoc.Y < _yMin || dmtxPixelLoc.Y > _yMax)
        {
            return DmtxRange.DmtxRangeBad;
        }

        return DmtxRange.DmtxRangeGood;
    }

    private void SetDerivedFields()
    {
        _jumpSize = _extent + 1;
        _pixelTotal = 2 * _extent - 1;
        _startPos = _extent / 2;
        _pixelCount = 0;
        _xCenter = (_yCenter = _startPos);
    }
} 