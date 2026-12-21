using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Shared;

namespace Presenter
{
    public class MainPresenter
    {
        private readonly IModel _model;
        private readonly IView _view;
        public MainPresenter(IModel model, IView view)
        {
            _model = model;
            _view = view;
        }
    }
}
