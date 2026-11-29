using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class UIMaskInverser : Image
    {
            public override Material GetModifiedMaterial(Material baseMaterial)
            {
                Material modifiedMaterial = base.GetModifiedMaterial(baseMaterial);

                if (modifiedMaterial != null)
                {
                    Material instanceMaterial = new(modifiedMaterial);

                    instanceMaterial.SetInt("_Stencil", 1);
                    instanceMaterial.SetInt("_StencilComp", (int)CompareFunction.NotEqual);

                    return instanceMaterial;
                }

                return modifiedMaterial;
            }

            protected override void OnEnable()
            {
                base.OnEnable();
                SetMaterialDirty();
            }

            //private Material _cachedMaterial;

            //public override Material materialForRendering
            //{
            //    get
            //    {
            //        if (_cachedMaterial == null)
            //            _cachedMaterial = new Material(base.materialForRendering);

            //        Material baseMaterial = base.materialForRendering;

            //        if (_cachedMaterial.shader != baseMaterial.shader)
            //            _cachedMaterial.shader = baseMaterial.shader;

            //        _cachedMaterial.CopyPropertiesFromMaterial(baseMaterial);
            //        _cachedMaterial.SetInt("_StencilComp", (int)CompareFunction.NotEqual);

            //        return _cachedMaterial;
            //    }
            //}

        //    protected override void OnEnable()
        //{
        //    base.OnEnable();
        //    SetAllDirty();
        //}

        //protected override void OnDestroy()
        //{
        //    base.OnDestroy();

        //    if (Application.isPlaying)
        //        Destroy(_cachedMaterial);
        //    else
        //        DestroyImmediate(_cachedMaterial);
        //}
    }
}